using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // واجهة تمثل إمكانية طلب خدمة للغرفة
    public interface IRoomServiceable
    {
        void RequestService(RoomServiceType serviceType);
    }
    // واجهة أساسية للغرفة
    public interface IRoom
    {
        void Book();
        void Cancel();
        string GetInfo();
    }
}
