using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LARSWG
{
    /// <summary>Rand2 generates random number uniformly ditributed [0,1] (from NR)</summary>
    public sealed class Rand2
    {
        static Rand2 instance = null;
        static readonly object padlock = new object();

        int IM1,IM2;
	    int IA1,IA2,IQ1,IQ2;
	    int IR1,IR2,NTAB;
	    int idum, idum2, iy;
	    int[] iv = new int[32];  // equals NTAB
   	    int IMM1;
        int NDIV;
        double Eps;
        double RNMX;
        double AM;

 
        /// <summary>Only one instance of Rand2 exist
        /// Rand2 x = Rand2.Instanse(); x.value()
        /// </summary>
        public static Rand2 Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null) instance = new Rand2();
                    return instance;
                }
            }
        }

        /// <summary>Private constractor. Called once </summary>
        private Rand2()
        {
            IM1=2147483563;
            IM2=2147483399;
	        IA1=40014;
            IA2=40692;
            IQ1=53668;
            IQ2=52774;
	        IR1=12211;
            IR2=3791;
            NTAB=32;
            IMM1=IM1-1;
            NDIV=1+IMM1/NTAB;
            Eps=3.0e-16;
            RNMX=1.0-Eps;
            AM=1.0/(IM1);
       
            idum2=123456789;
            iy=0;
            init(4409);

         }
         
        /// <summary>Initialise Rand2 with a new seed </summary>
        public void init(int seed)
        {
            int j,k;

		    idum =(seed<=0 ? 1 : seed);
		    idum2=idum;
		    for (j=NTAB+7;j>=0;j--) 
            {
			    k=idum/IQ1;
			    idum=IA1*(idum-k*IQ1)-k*IR1;
			    if (idum < 0) idum += IM1;
			    if (j < NTAB)iv[j] = idum;
            }
	        iy=iv[0];
        }
  
        /// <summary>Return random uniformly distributed value [0,1] </summary>
        public double value()
        {
	        int j,k;
	        double temp;

                 k=idum/IQ1;
	            idum=IA1*(idum-k*IQ1)-k*IR1;
	            if (idum < 0) idum += IM1;
	            k=idum2/IQ2;
	            idum2=IA2*(idum2-k*IQ2)-k*IR2;
	            if (idum2 < 0) idum2 += IM2;
	            j=iy/NDIV;
	            iy=iv[j]-idum2;
	            iv[j] = idum;
	            if (iy < 1) iy += IMM1;
	            if ((temp=AM*iy) > RNMX) return RNMX;
	            else return temp;

 
      }

    }
}
