using System;
using Domain.Enumerations;

namespace Domain.Models
{
	public class Component
	{
        public Guid Id { get; set; }
        public string Name { get; set; } 
		public double PrecisionLevel { get; set; }
		public string ManufactureMaterial { get; set; }
		public string ManufactureCountry { get; set; }
		public ComponentStatus CStatus { get; set; }


		public Component()
		{
			Id = Guid.Empty;
			Name = string.Empty;
			PrecisionLevel = 0;
			ManufactureMaterial = string.Empty;
			ManufactureCountry = string.Empty;
			CStatus = ComponentStatus.Ordered;
		}

		public Component(string name, double plevel, string mmaterial, string mcountry, ComponentStatus cstatus)
		{
			if(plevel >= 0.001 && plevel <= 0.100)
			{
				PrecisionLevel = plevel;
			}
			else
			{
                Console.WriteLine("The required level of production precision must be in the range of 0.001 and up to 0.100mm tolerance");
				PrecisionLevel = 0;
            }

            Id = Guid.NewGuid();
            Name = name;
            ManufactureMaterial = mmaterial;
			ManufactureCountry = mcountry;
			CStatus = cstatus;
		}
	}
}
