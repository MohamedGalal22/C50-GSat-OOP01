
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

}
