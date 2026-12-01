using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filepath;

        public string FilePath
        {
            get { return filepath; }
            set { filepath = value; }
        }

        //Constructor
        public DeviceStorage(string csv_filepath)
        {
            this.FilePath = csv_filepath;
        }

        public bool Fileexists()
        {
            return File.Exists(FilePath);
        }

        public List<SmartDevice> Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filepath);

            foreach (string line in lines)
            {
                devices.Add(FromCsv(line));
            }

            return devices;
        }


        private SmartDevice FromCsv(string line)
        {
            string[] parts = line.Split(','); 

            // Split line by comma into relevant variables
            string types = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool on = bool.Parse(parts[3]);

            switch (types)
            {
                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, on);
                    break;
                case "Speaker":
                    int volume = int.Parse(parts[4]);
                    bool playing = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, playing, id, name, on);
                    break;
                case "Thermostat":
                    double current = double.Parse(parts[4]);
                    double target = double.Parse(parts[5]);
                    return new SmartThermostat(id, name, on, current, target);
                    break;
                case "Camera":
                    string resolution = parts[4];
                    bool recording = bool.Parse(parts[5]);
                    return new SmartSecurityCamera(id, name, on, resolution, recording);
                    break;
                default:
                    throw new ArgumentException("Unknown device type: " + types);
                    break;

            }
        }
    }
}
