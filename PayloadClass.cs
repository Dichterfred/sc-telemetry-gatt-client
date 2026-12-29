using System.Text;

namespace Payload
{
    class Packet
{
    private Payload payload1 = new Payload();


    public void setValues(int hunger = 0x00, int thirst = 0x00, int health = 0x00, int heartrate = 0x00, int textType = 0x00, int indexPart = 0x00, string locationText = "Space")
    {
        payload1.hunger = (byte)hunger;
        payload1.thirst = (byte)thirst;
        payload1.health = (byte)health;
        payload1.heartrate = (byte)heartrate;
        payload1.textType = (byte)textType;
        payload1.indexPart = (byte)indexPart;
        payload1.locationID = 0x00;
        payload1.locationText = Encoding.ASCII.GetBytes(locationText);
    }

    public Payload getValues()
    {
        return payload1;
    }

    public byte[] getPayloadAsBytes()
        {
            byte[] a = {
                payload1.version,
                payload1.hunger,
                payload1.thirst,
                payload1.health,
                payload1.heartrate,
                payload1.textType,
                payload1.indexPart,
                payload1.locationID,
            };
            foreach (var item in payload1.locationText)
            {
                a.Append(item);
            }
            return a;
        }

    public struct Payload
    {
        public byte version;
        public byte hunger;
        public byte thirst;
        public byte health;
        public byte heartrate;
        public byte textType;
        public byte indexPart;
        public byte locationID;
        public byte[] locationText;

        public Payload() 
        {
            version = 3;
        }
        
    }
}
}
