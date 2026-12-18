using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LARSWG
{
    /// <summary> STGRegion is a singleton for access parameters for sites in Region (ELPIS) </summary>
    public sealed class STGRegion
    {
        /// <summary> Allocate ourselves. We have a private constructor, so no one else can.</summary>
        static STGRegion instance = null;
 
        /// <summary> padlock garantees safe multithread execution </summary>
        static readonly object padlock = new object();

        public SiteBase region;
      //  public Storage dataStorage;

        /// <summary>  Access STGRegion.Instance to get a reference to the STGRegion singleton object.
        /// Then call methods on that instance.
        /// </summary>
        public static STGRegion Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null) instance = new STGRegion();
                    return instance;
                }
            }
        }

        /// <summary> This is a private constructor, executed only once </summary> 
        private STGRegion()
        {
            List<String> fileData = new List<String>();
            LarsWGNames wgn = LarsWGNames.Instance;

            string fileName = wgn.SFSRegionPath + "\\Larswg.rex";

            fileData =   LWGFunctions.ReadFileToStringList(fileName);

            region = new SiteBase(fileData);
        }

        /// <summary> Return interpolated WG by mixing 2 closest sites from ELPIS
        /// No adjustment for elevation is made
        /// </summary>
        public WGP Interpolate(String SiteName, double Lon, double Lat, double Alt)
        {

            WGP WG, WG1, WG2;
 
            double GridSize=25;

            String WGSitePath;
 
            Site SelectedSite1, SelectedSite2, TargetSite;

            List<String> fileData = new List<string>();
            
            double p1, p2, r, r1, r2;

            LarsWGNames wgn = LarsWGNames.Instance;

            // Check if imput data are correct

            if( -180 > Lon || Lon > 180 || Lat <-90 || Lat > 90 || Alt < 0 || Alt > 5000) throw new Exception("Interpolate ELPIS: input is incorrect");


            lock (padlock)
            {

                //  Select SiteInRegion with minimum distance to TargetSite

                TargetSite = new Site("tmp", Lon, Lat, Alt, 30);

                region.Select(TargetSite, out SelectedSite1);
                region.Select(TargetSite, out SelectedSite2);
                region.AllSites();

                r1 = LWGFunctions.DistanceLatLon(TargetSite.Lat, TargetSite.Lon, SelectedSite1.Lat, SelectedSite1.Lon);
                r2 = LWGFunctions.DistanceLatLon(TargetSite.Lat, TargetSite.Lon, SelectedSite2.Lat, SelectedSite2.Lon);

                r = r1 + r2;

                if (r > 0)
                {
                    p1 = r2/r;
                    p2 = r1/r;
                }
                else
                {
                    p1 = 1.0;
                    p2 = 0.0;
                }

                // Check if the TargetSite is inside the Region's mask, e.g. within GridSize distance
                if (r1 > GridSize) throw new Exception("Data for this site is not available");

                // If r2 > GridSize, use A1 only (p1 = 1.0, p2 = 0.0)
                if (r2 > GridSize)
                {
                    p1 = 1.0;
                    p2 = 0.0;
                }

                // Load WG1 and WG2 with SelectedSite1 and SelectedSite2 from ELPIS

                // 1 site
                WGSitePath = wgn.SFSRegionPath + SelectedSite1.Name + wgn.TagWGext;
                fileData = LWGFunctions.ReadFileToStringList(WGSitePath);
                WG1 = new WGP(fileData);
                fileData.Clear();

                // 2 site
                WGSitePath = wgn.SFSRegionPath + SelectedSite2.Name + wgn.TagWGext;
                fileData = LWGFunctions.ReadFileToStringList(WGSitePath);
                WG2 = new WGP(fileData);
                fileData.Clear();
            }

            // Create WG by mixing WG1 and WG2

            WG = new WGP();
            WG.init(SiteName, Lon, Lat, Alt);

            // No adjustment of climatic variables for differences in altitude
            WG.mix(WG1,p1, WG2,p2);

            return WG;

        }
    }
}
