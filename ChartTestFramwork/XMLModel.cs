using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChartTestFramwork
{
    internal class XMLModel : IModelLocalData
    {

        private IViewECG viewEKG;
        private IModelECGDevice modelECGDevice;
        private IControllerECG controllerECG;

        private XDocument doc;
        private string xmldatei;

        IViewECG IModelLocalData.ViewEKG { set => viewEKG = value; }
        IModelECGDevice IModelLocalData.ModelECGDevice { set => modelECGDevice = value; }
        IControllerECG IModelLocalData.ControllerECG { set => controllerECG = value; }

        public XMLModel() 
        {
            xmldatei = "EKG_" + DateTime.Now.ToString("yyMMdd_HHmmss") + ".xml";
            doc = new XDocument(
                new XElement("EKGDaten",
                    new XAttribute("Start", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))));
        }

        List<double> IModelLocalData.get24hData()
        {
            throw new NotImplementedException();
        }

        void IModelLocalData.saveLiveData(ECGValue aktuellerWert)
        {
            doc.Root.Add(new XElement("Messwert",
                new XAttribute("Zeit", aktuellerWert.TimeStamp),
                aktuellerWert.Value));
            doc.Save(xmldatei);
        }

        void IModelLocalData.set24hData(ECGValue aktuellerWert)
        {
            throw new NotImplementedException();
        }
    }
}
