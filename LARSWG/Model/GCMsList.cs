using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LARSWG
{
    /// <summary> GCMs is a singleton for global access of GCM names from CMIP5</summary>
    public sealed class GCMs
    {

        /// <summary> Allocate ourselves. We have a private constructor, so no one else can.</summary>
        static GCMs instance = null;

        /// <summary> padlock garantees safe multithread execution </summary>
        static readonly object padlock = new object();

        /// <summary>List of GCM names from Ensemble</summary>
        public List<string> gcm;
        /// <summary>rcp[k] and prd[k] corresponding to individual gcm k </summary>
        public List<string> [] rcp, prd;

        public Dictionary<string, double> RCP26, RCP45, RCP85, ssp126, ssp245, ssp585;



        /// <summary>  Access GCMsList.Instance to get a reference to the LarsWGNames singleton object.
        /// Then call methods on that instance.
        /// </summary>
        public static GCMs Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null) instance = new GCMs();
                    return instance;
                }
            }
        }

        /// <summary> This is a private constructor, executed only once </summary> 
        private GCMs()
        {
            List<String> INIfile = new List<String>();
            gcm = new List<String>();

            // CO2 concentration for IPCC AR5
            //    CO2    	2000	2010	2020	2030	2040	2050	2060	2070	2080	2090
            // RCP2.6       369     389     412     430     440     442     441     437     432     426     
            // RCP4.5	    369	    389	    412	    435	    460	    487	    509	    524	    531	    533
            // RCP8.5	    369	    389	    415	    449	    489	    541	    604	    677	    758	    844

            // SPP.CO2 interpolated for IPCC AR6
            // Meinshausen et al (2020) The shared socio-economic pathway (SSP) greenhouse gas concentrations and their extensions to 2500 Geosci. Model Dev., 13, 3571–3605, 2020, https://doi.org/10.5194/gmd-13-3571-2020
            //          2000    2010.0  2020.0  2030.0  2040.0  2050    2060.0  2070.0  2080.0  2090.0  2100
            //  ssp126  369     389.0   412.0   436.0   452.7   469.3   474.0   472.0   465.9   455.8   445.6
            //  ssp245  369     389.0   412.0   444.6   475.7   506.9   534.3   561.8   581.0   591.9   602.8
            //  ssp585  369     389.0   412.0   452.0   500.2   562.8   652.5   753.9   868.4   1001.8  1135.2

            ssp126 = new Dictionary<string, double>()
            {
                {"2011-2030", 412.0},
                {"2021-2040", 436.0},
                {"2031-2050", 452.7},
                {"2041-2060", 469.3},
                {"2051-2070", 474.0},
                {"2061-2080", 472.0},
                {"2071-2090", 465.9},
                {"2081-2100", 455.8}
            };

            ssp245 = new Dictionary<string, double>()
            {
                {"2011-2030", 412.0},
                {"2021-2040", 444.6},
                {"2031-2050", 475.7},
                {"2041-2060", 506.9},
                {"2051-2070", 534.3},
                {"2061-2080", 561.8},
                {"2071-2090", 581.0},
                {"2081-2100", 591.9}
            };

            ssp585 = new Dictionary<string, double>()
            {
                {"2011-2030", 412.0},
                {"2021-2040", 452.0},
                {"2031-2050", 500.2},
                {"2041-2060", 562.8},
                {"2051-2070", 652.5},
                {"2061-2080", 753.9},
                {"2071-2090", 868.4},
                {"2081-2100", 1001.8}
            };
            RCP26 = new Dictionary<string, double>()
            {
               {"2011-2030", 412},
               {"2021-2040", 430},
               {"2031-2050", 440},
               {"2041-2060", 442},
               {"2051-2070", 441},
               {"2061-2080", 437},
               {"2071-2090", 432},
               {"2081-2100", 426}
            };

            RCP45 = new Dictionary<string, double>()
            {
               {"2011-2030", 411},
               {"2021-2040", 435},
               {"2031-2050", 460},
               {"2041-2060", 487},
               {"2051-2070", 509},
               {"2061-2080", 524},
               {"2071-2090", 531},
               {"2081-2100", 533}
            };

            RCP85 = new Dictionary<string, double>()
            {
               {"2011-2030", 415},
               {"2021-2040", 449},
               {"2031-2050", 489},
               {"2041-2060", 541},
               {"2051-2070", 604},
               {"2061-2080", 677},
               {"2071-2090", 758},
               {"2081-2100", 844}
            };



            LarsWGNames wgn = LarsWGNames.Instance;

  
            // read list of GCMs
            String GCMPath = wgn.SFSENSPath+"GCMs.ini";
            INIfile = LWGFunctions.ReadFileToStringList(GCMPath);
            gcm = LWGFunctions.ReadListFmSection(INIfile, "[GCM]");

            // read rcp[k] and prd[k] for individual gcm k
            
            rcp = new List<string>[gcm.Count];
            prd = new List<string>[gcm.Count];

            for (int k = 0; k < gcm.Count; ++k)
            {
                GCMPath = wgn.SFSENSPath + gcm[k] + "\\" + gcm[k] + ".ini";
                INIfile = LWGFunctions.ReadFileToStringList(GCMPath);
                rcp[k] = LWGFunctions.ReadListFmSection(INIfile, "[EMISSIONS]");
                prd[k] = LWGFunctions.ReadListFmSection(INIfile, "[PERIODS]");
            }

        }


    }
}
