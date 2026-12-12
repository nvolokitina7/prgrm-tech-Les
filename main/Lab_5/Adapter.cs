using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp20
{
    public interface IResistanceRadio
    {
        void Broadcast(string message);
    }
    public class CapitolTransmitter
    {
        public void TransmitCapitolSignal(int districtCode, string encryptedText)
        {
            Console.WriteLine($"[Канал Капитолия | Дистрикт {districtCode}]: {encryptedText}");
        }
    }
    public class CapitolRadioAdapter : IResistanceRadio
    {
        private readonly CapitolTransmitter _capitolDevice;
        public CapitolRadioAdapter(CapitolTransmitter capitolDevice)
        {
            _capitolDevice = capitolDevice;
        }
        public void Broadcast(string message)
        {
            string upperMessage = message.ToUpper();
            _capitolDevice.TransmitCapitolSignal(13, upperMessage);
        }
    }
}
