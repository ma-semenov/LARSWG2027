using System;

namespace LARSWG
{
   public class EDomain
    {
       public String Name {get; private set; }
       public double tlx {get; private set; }
       public double tly {get; private set; }
       public double brx {get; private set; }
       public double bry {get; private set; }

 
        public EDomain(String name, double x0, double y0, double x1, double y1)
        {

            Name = name;
            tlx = x0;
            tly = y0;
            brx = x1;
            bry = y1;
        }
    }
}
