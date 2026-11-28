-- WashTrack: schema, signup trigger, RLS, storage, seed
create table public.profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  full_name text not null default '', email text not null, phone_number text,
  role text not null default 'User' check (role in ('User','Admin')),
  default_address text, latitude double precision, longitude double precision);
create table public.laundry_services (
  id serial primary key, name text not null, description text, price_per_unit numeric(10,2) not null,
  unit_label text not null default 'kg', estimated_minutes int not null default 120, is_active boolean not null default true);
create table public.time_slots (
  id serial primary key, slot_date date not null, window_label text not null,
  max_bookings int not null default 5, current_bookings int not null default 0);
create table public.laundry_orders (
  id serial primary key,
  tracking_code text unique not null default ('WT-' || upper(substr(md5(random()::text),1,6))),
  customer_id uuid not null references public.profiles(id),
  time_slot_id int references public.time_slots(id),
  pickup_address text not null, pin_latitude double precision, pin_longitude double precision, special_instructions text,
  current_stage text not null default 'PickedUp' check (current_stage in ('PickedUp','Washing','Drying','Folding','Ready','OutForDelivery','Completed')),
  payment_method text not null check (payment_method in ('GCash','Maya','Wallet','COD')),
  payment_status text not null default 'Pending' check (payment_status in ('Pending','Paid','CodUncollected','CodCollected','Refunded')),
  payment_reference text, total_amount numeric(10,2) not null, estimated_ready_at timestamptz,
  created_at timestamptz not null default now());
create table public.order_stage_logs (
  id serial primary key, order_id int not null references public.laundry_orders(id) on delete cascade,
  stage text not null, note text, changed_at timestamptz not null default now());
create table public.wallets (
  id serial primary key, user_id uuid unique not null references public.profiles(id),
  balance numeric(10,2) not null default 0 check (balance >= 0), updated_at timestamptz not null default now());
create table public.wallet_transactions (
  id serial primary key, wallet_id int not null references public.wallets(id),
  type text not null check (type in ('TopUp','Payment','Refund')), provider text,
  amount numeric(10,2) not null, reference_code text, created_at timestamptz not null default now());
create table public.shop_workload (
  id int primary key default 1 check (id = 1), active_washers int not null default 4, active_dryers int not null default 4,
  active_orders_in_queue int not null default 0, base_turnaround_minutes int not null default 150, updated_at timestamptz not null default now());

-- helpers (security definer avoids RLS recursion)
create function public.is_admin() returns boolean language sql security definer stable set search_path = public
as $$ select exists(select 1 from public.profiles where id = auth.uid() and role = 'Admin') $$;
create function public.my_role() returns text language sql security definer stable set search_path = public
as $$ select role from public.profiles where id = auth.uid() $$;

-- signup trigger: profile (User) + empty wallet
create function public.handle_new_user() returns trigger language plpgsql security definer set search_path = public as $$
begin
  insert into public.profiles (id, full_name, email) values (new.id, coalesce(new.raw_user_meta_data->>'full_name',''), new.email);
  insert into public.wallets (user_id, balance) values (new.id, 0.00);
  return new;
end $$;
create trigger on_auth_user_created after insert on auth.users for each row execute function public.handle_new_user();

-- new order: check slot capacity, count the booking, write first stage log
create function public.on_order_created() returns trigger language plpgsql security definer set search_path = public as $$
begin
  if new.time_slot_id is not null then
    update public.time_slots set current_bookings = current_bookings + 1
      where id = new.time_slot_id and current_bookings < max_bookings;
    if not found then raise exception 'That time slot is full'; end if;
  end if;
  insert into public.order_stage_logs (order_id, stage, note) values (new.id, 'PickedUp', 'Booking received');
  return new;
end $$;
create trigger order_created after insert on public.laundry_orders for each row execute function public.on_order_created();

-- wallet money moves only through this function (top up, pay, refund)
create function public.wallet_apply(p_amount numeric, p_type text, p_provider text, p_ref text) returns numeric
language plpgsql security definer set search_path = public as $$
declare w public.wallets;
begin
  select * into w from public.wallets where user_id = auth.uid() for update;
  if p_type not in ('TopUp','Payment') then raise exception 'Invalid type'; end if;
  if p_amount <= 0 then raise exception 'Amount must be positive'; end if;
  update public.wallets set balance = balance + (case when p_type = 'TopUp' then p_amount else -p_amount end), updated_at = now()
    where id = w.id returning balance into p_amount;
  insert into public.wallet_transactions (wallet_id, type, provider, amount, reference_code)
    values (w.id, p_type, p_provider, abs(p_amount), p_ref);
  return p_amount;
end $$;

-- RLS
alter table public.profiles enable row level security;
alter table public.laundry_services enable row level security;
alter table public.time_slots enable row level security;
alter table public.laundry_orders enable row level security;
alter table public.order_stage_logs enable row level security;
alter table public.wallets enable row level security;
alter table public.wallet_transactions enable row level security;
alter table public.shop_workload enable row level security;

create policy "own profile or admin read" on public.profiles for select using (id = auth.uid() or public.is_admin());
create policy "own profile update (no role change)" on public.profiles for update using (id = auth.uid()) with check (id = auth.uid() and role = public.my_role());
create policy "admin manage profiles" on public.profiles for all using (public.is_admin());
create policy "anyone signed in reads services" on public.laundry_services for select to authenticated using (true);
create policy "admin manage services" on public.laundry_services for all using (public.is_admin());
create policy "anyone signed in reads slots" on public.time_slots for select to authenticated using (true);
create policy "admin manage slots" on public.time_slots for all using (public.is_admin());
create policy "own orders or admin read" on public.laundry_orders for select using (customer_id = auth.uid() or public.is_admin());
create policy "user creates own order" on public.laundry_orders for insert with check (customer_id = auth.uid());
create policy "admin updates orders" on public.laundry_orders for update using (public.is_admin());
create policy "own logs or admin read" on public.order_stage_logs for select
  using (public.is_admin() or exists(select 1 from public.laundry_orders o where o.id = order_id and o.customer_id = auth.uid()));
create policy "admin writes logs" on public.order_stage_logs for insert with check (public.is_admin());
create policy "own wallet or admin read" on public.wallets for select using (user_id = auth.uid() or public.is_admin());
create policy "own transactions or admin read" on public.wallet_transactions for select
  using (public.is_admin() or exists(select 1 from public.wallets w where w.id = wallet_id and w.user_id = auth.uid()));
create policy "signed in reads workload" on public.shop_workload for select to authenticated using (true);
create policy "admin updates workload" on public.shop_workload for update using (public.is_admin());

-- storage: care label photos, one folder per user
insert into storage.buckets (id, name, public) values ('care-labels','care-labels', false) on conflict do nothing;
create policy "upload own care label" on storage.objects for insert to authenticated
  with check (bucket_id = 'care-labels' and (storage.foldername(name))[1] = auth.uid()::text);
create policy "read own care label or admin" on storage.objects for select to authenticated
  using (bucket_id = 'care-labels' and ((storage.foldername(name))[1] = auth.uid()::text or public.is_admin()));

-- seed
insert into public.shop_workload (id) values (1);
insert into public.laundry_services (name, description, price_per_unit, unit_label, estimated_minutes) values
  ('Wash & Fold','Everyday clothes',60,'kg',120),('Wash & Press','Washed and ironed',90,'kg',180),
  ('Dry Clean','Delicate items',180,'piece',300),('Comforter / Bulky','Blankets and comforters',140,'piece',240),
  ('Detergent + Fabric Conditioner','Add-on',25,'load',0);
insert into public.time_slots (slot_date, window_label, max_bookings)
  select d, w, 5 from (values (current_date),(current_date+1)) a(d),
  (values ('8:00 - 10:00 AM'),('10:00 AM - 12:00 PM'),('1:00 - 3:00 PM'),('3:00 - 5:00 PM')) b(w);

-- Sample orders: sign up 1+ customers in the app first, then run this block (it uses the first User profile).
do $$ declare c uuid; s text; i int := 0; begin
  select id into c from public.profiles where role = 'User' limit 1;
  if c is null then return; end if;
  foreach s in array array['PickedUp','Washing','Drying','Folding','Ready','OutForDelivery'] loop
    i := i + 1;
    insert into public.laundry_orders (customer_id, time_slot_id, pickup_address, current_stage, payment_method, payment_status, total_amount, estimated_ready_at)
    values (c, (select id from public.time_slots order by id limit 1), 'Lapu-Lapu City, near the plaza', s,
            case when i = 1 then 'COD' else 'GCash' end, case when i = 1 then 'CodUncollected' else 'Paid' end, 180 + i * 30, now() + (7 - i) * interval '1 hour');
  end loop;
end $$;
