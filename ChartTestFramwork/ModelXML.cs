using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace ChartTestFramwork
{
    internal class ModelXML : IModelLocalData
    {
        private IViewECG viewECG;
        private IModelECGDevice modelECGDevice;
        private IControllerECG controllerECG;
        private XDocument doc;

        IViewECG IModelLocalData.ViewEKG
        {
            set => viewECG = value;
        }

        IModelECGDevice IModelLocalData.ModelECGDevice
        {
            set => modelECGDevice = value;
        }

        IControllerECG IModelLocalData.ControllerECG
        {
            set => controllerECG = value;
        }

        public ModelXML()
        {
            if (File.Exists("EKGWerte.xml"))
            {
                doc = XDocument.Load("EKGWerte.xml");
            }
            else
            {
                doc = new XDocument(
                    new XElement("EKGWerte")
                );

                doc.Save("EKGWerte.xml");
            }
        }

        List<double> IModelLocalData.get24hData()
        {
            List<double> werte = new List<double>();

            foreach (XElement e in doc.Descendants("Wert"))
            {
                werte.Add((double)e.Element("Value"));
            }

            return werte;
        }

        void IModelLocalData.saveLiveData(ECGValue aktuellerWert)
        {
            doc.Element("EKGWerte").Add(
                new XElement("Wert",
                    new XElement("Value", aktuellerWert.Value),
                    new XElement("TimeStamp", aktuellerWert.TimeStamp)
                )
            );

            doc.Save("EKGWerte.xml");
        }

        void IModelLocalData.set24hData(ECGValue aktuellerWert)
        {
            doc.Element("EKGWerte").Add(
                new XElement("Wert",
                    new XElement("Value", aktuellerWert.Value),
                    new XElement("TimeStamp", aktuellerWert.TimeStamp)
                )
            );
        }
    }
}