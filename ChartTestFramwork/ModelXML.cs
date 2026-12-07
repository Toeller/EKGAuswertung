using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChartTestFramwork
{
    internal class ModelXML : IModelLocalData
    {
        private IViewECG viewECG;
        private IModelECGDevice modelECGDevice;
        private IControllerECG controllerECG;
        private XDocument doc;

        IViewECG IModelLocalData.ViewEKG { set => viewECG = value; }
        IModelECGDevice IModelLocalData.ModelECGDevice { set => modelECGDevice = value; }
        IControllerECG IModelLocalData.ControllerECG { set => controllerECG = value; }

        public ModelXML()
        {
            doc = new XDocument(new XElement("Messwerte"));
            doc.Save("Messwerte.xml");

        } 

        List<double> IModelLocalData.get24hData()
        {
            List<double> werte = new List<double>();

            foreach (XElement e in doc.Descendants("Messwert"))
            {
                werte.Add((double)e.Element("Value"));

            } 

            return werte;

        } 

        void IModelLocalData.saveLiveData(ECGValue aktuellerWert)
        {
            doc.Element("Messwerte").Add(
                new XElement("Messwert",
                    new XElement("Value", aktuellerWert.Value),
                    new XElement("TimeStamp", aktuellerWert.TimeStamp)
                )
            );

            doc.Save("Messwerte.xml");

        } 

        void IModelLocalData.set24hData(ECGValue aktuellerWert)
        {
            doc.Element("Messwerte").Add(
                new XElement("Messwert",
                    new XElement("Value", aktuellerWert.Value),
                    new XElement("TimeStamp", aktuellerWert.TimeStamp)
                )
            );

        } 

    } 

} 