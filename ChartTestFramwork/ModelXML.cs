using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChartTestFramwork
{
    class ModelXML : IModelLocalData
    {
        private XDocument doc;
        private IViewECG viewECG;
        private IModelECGDevice modelECGDevice;
        private IControllerECG controllerECG;
        IViewECG IModelLocalData.ViewEKG { set => viewECG=value; }
        IModelECGDevice IModelLocalData.ModelECGDevice { set => modelECGDevice=value; }
        IControllerECG IModelLocalData.ControllerECG { set => controllerECG=value; }
        public ModelXML()
        {
            doc=new XDocument(new XElement("EKG_Messwerte"));
            doc.Save("EKG_Messwerte.xml");
        }
        List<double> IModelLocalData.get24hData()
        {
            throw new NotImplementedException();
        }

        void IModelLocalData.saveLiveData(ECGValue aktuellerWert)
        {
            doc.Root.Add(new XElement("Messwert",
                                        new XElement("Wert",aktuellerWert.Value),
                                        new XElement ("Datum",aktuellerWert.TimeStamp)
                                     )
                        );
            doc.Save("EKG_Messwerte.xml");
        }

        void IModelLocalData.set24hData(ECGValue aktuellerWert)
        {
            throw new NotImplementedException();
        }
    }
}
