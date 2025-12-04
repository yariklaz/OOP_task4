using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_3_1_
{
    public class Mountain : IGeographicalObject
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public double HighestPoint { get; set; }

        public string GetInfo()
        {
            return $"Гора: {Name}. Опис: {Description}. \nКоординати: [{X}; {Y}]. \nНайвища точка: {HighestPoint} м.";
        }
    }
}
