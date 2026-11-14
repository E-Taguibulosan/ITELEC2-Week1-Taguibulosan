class Order
{
    public string CustomerName { get; }
    public decimal TotalAmount { get; }
    public bool IsCompleted { get; private set; }
    public bool IsCancelled { get; private set; }

    public Order(string customerName, decimal totalAmount)
    {
        CustomerName = customerName;
        TotalAmount = totalAmount;
    }

    // Rule: a cancelled order cannot be completed
    public bool Complete()
    {
        if (IsCancelled) return false;
        IsCompleted = true;
        return true;
    }

    // Rule: a completed order cannot be cancelled
    public bool Cancel()
    {
        if (IsCompleted) return false;
        IsCancelled = true;
        return true;
    }
}
