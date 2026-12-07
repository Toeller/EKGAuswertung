using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChartTestFramwork
{
    internal class ModelLiveData : IModelLocalData
    {
        private IViewECG viewEKG;
        private IModelECGDevice modelEKGDevice;
        private IControllerECG controllerEKG;

        private List<ECGValue> liveData = new List<ECGValue>();
        IViewECG IModelLocalData.ViewEKG { set => viewEKG = value; }

        IModelECGDevice IModelLocalData.ModelECGDevice { set => modelEKGDevice = value; }

        IControllerECG IModelLocalData.ControllerECG { set => controllerEKG = value; }

        List<double> IModelLocalData.get24hData()
        {
            throw new NotImplementedException();
        }

        void IModelLocalData.saveLiveData(ECGValue aktuellerWert)
        {
            speicherWert(aktuellerWert);
        }
        private void speicherWert(ECGValue aktuellerWert)
        {
            liveData.Add(aktuellerWert);
        }

        void IModelLocalData.set24hData(ECGValue aktuellerWert)
        {
            throw new NotImplementedException();
        }
    }
}
