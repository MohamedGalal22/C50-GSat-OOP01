
namespace OOPSession01;

internal struct DeliveryCenter
{
    private Shipment[] shipments;

    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    public Shipment this[int index]
    {
        get
        {
            if(shipments != null && index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }
            return default;
        }
        set
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (var shipment in shipments)
            {
                if (shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }
            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if(shipments == null || string.IsNullOrWhiteSpace(shipment.TrackingCode))
        {
            return false;
        }

        for(int i = 0; i < shipments.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }
}
