namespace WashTrack.Domain;

public enum UserRole { User, Admin }
public enum OrderStage { PickedUp, Washing, Drying, Folding, Ready, OutForDelivery, Completed }
public enum PaymentMethod { GCash, Maya, Wallet, COD }
public enum PaymentStatus { Pending, Paid, CodUncollected, CodCollected, Refunded }

public class UserProfile { public Guid Id { get; set; } public string FullName { get; set; } = ""; public string Email { get; set; } = ""; public string? PhoneNumber { get; set; } public UserRole Role { get; set; } public string? DefaultAddress { get; set; } }
public class LaundryServiceItem { public int Id { get; set; } public string Name { get; set; } = ""; public decimal PricePerUnit { get; set; } public string UnitLabel { get; set; } = "kg"; public int EstimatedMinutes { get; set; } public bool IsActive { get; set; } }
public class TimeSlot { public int Id { get; set; } public DateOnly SlotDate { get; set; } public string WindowLabel { get; set; } = ""; public int MaxBookings { get; set; } public int CurrentBookings { get; set; } public bool IsFull => CurrentBookings >= MaxBookings; }
public class LaundryOrder { public int Id { get; set; } public string TrackingCode { get; set; } = ""; public Guid CustomerId { get; set; } public int? TimeSlotId { get; set; } public string PickupAddress { get; set; } = ""; public OrderStage CurrentStage { get; set; } public PaymentMethod PaymentMethod { get; set; } public PaymentStatus PaymentStatus { get; set; } public decimal TotalAmount { get; set; } public DateTime? EstimatedReadyAt { get; set; } public DateTime CreatedAt { get; set; } }
public class OrderStageLog { public int Id { get; set; } public int OrderId { get; set; } public OrderStage Stage { get; set; } public string? Note { get; set; } public DateTime ChangedAt { get; set; } }
public class WalletAccount { public int Id { get; set; } public Guid UserId { get; set; } public decimal Balance { get; set; } }
public class WalletTransaction { public int Id { get; set; } public string Type { get; set; } = ""; public string? Provider { get; set; } public decimal Amount { get; set; } public string? ReferenceCode { get; set; } public DateTime CreatedAt { get; set; } }
public class ShopWorkload { public int ActiveWashers { get; set; } = 4; public int ActiveDryers { get; set; } = 4; public int BaseTurnaroundMinutes { get; set; } = 150; public int OrdersInQueue { get; set; } }
