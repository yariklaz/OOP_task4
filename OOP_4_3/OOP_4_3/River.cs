using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_3
{
    public class River : GeographicalObject
    {
        public double FlowSpeed { get; set; }
        public double TotalLength { get; set; }

        public River(double x, double y, string name, string description, double flowSpeed, double totalLength)
            : base(x, y, name, description)
        {
            FlowSpeed = flowSpeed;
            TotalLength = totalLength;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\nШвидкість течії: {FlowSpeed} см/с\nДовжина: {TotalLength} км";
        }
    }
}
