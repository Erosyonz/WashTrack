-- Keeps shop_workload.active_orders_in_queue correct, so customers (who can only see their own orders) still get an honest ready-time estimate.
create function public.refresh_queue_count() returns trigger language plpgsql security definer set search_path = public as $$
begin
  update public.shop_workload set updated_at = now(), active_orders_in_queue =
    (select count(*) from public.laundry_orders where current_stage in ('PickedUp','Washing','Drying','Folding')) where id = 1;
  return null;
end $$;
create trigger orders_refresh_queue after insert or update of current_stage or delete on public.laundry_orders
  for each statement execute function public.refresh_queue_count();
update public.shop_workload set active_orders_in_queue =
  (select count(*) from public.laundry_orders where current_stage in ('PickedUp','Washing','Drying','Folding')) where id = 1;
