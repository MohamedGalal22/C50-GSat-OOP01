
namespace OOPSession01;

internal struct Shipment
{
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

    public string TrackingCode 
    {
        get => trackingCode;
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }
        }
    }
    public string Description 
    {
        get => description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }
    public double Weight 
    {
        get => weight;
        set
        {
            if(value > 0){
                weight = value;
            }
        }
    }
    public decimal DeliveryFee 
    {
        get => deliveryFee;
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }
    public DeliveryAddress Destination { get; set; }

    public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5M);

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50M;
        Destination = new DeliveryAddress("New York", "5th Avenue", 123);
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if(newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine("----- Shipment Details -----");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} kg");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:F2}");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:F2}");
        Console.WriteLine("----------------------------");
    }

}
