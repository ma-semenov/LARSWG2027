using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LARSWG
{
    public class Site
    {
        public String Name;
        public double Alt, Lon, Lat;
        public int NumYears;
        public bool  Status;   // true when a site is available for selection
 
        public Site()
        {
            Status = false;
        }

        public Site(String SiteName, double x, double y, double z, int  ny)
        {
            init(SiteName,x,y,z,ny);
        }

        public void init(String SiteName, double x, double y, double z, int  ny)
        {
            Name = SiteName;
            Lon = x;
            Lat = y;
            Alt =z;
            NumYears = ny;
            Status = true;
        }
        
        public void Copy(Site Source)
        {
            Name = Source.Name;
            Alt = Source.Alt;
            Lon = Source.Lon;
            Lat = Source.Lat;
            NumYears = Source.NumYears;
            Status = Source.Status;
        }

        public override String ToString()
        {

            return Name + '\t'+ String.Format("{0:0.00}", Lon)+'\t'+ String.Format("{0:0.00}", Lat)+'\t'+String.Format("{0:0.}", Alt)+'\t' + NumYears.ToString() + Environment.NewLine;

            // return Name + "\t" + Lon.ToString() + "\t" + Lat.ToString() + "\t" + Alt.ToString() + "\t" + NumYears.ToString() + Environment.NewLine;

        }
    }

    /// <summary>Holds and manipulate info from larswg.rex </summary>
    public class SiteBase
    {
        public List<Site>  sites = new List<Site>();
        int NumSites;

        #region Constractors & Init

        public SiteBase()
        {
            NumSites = 0;
        }

        public SiteBase(String FileName)
        {
            Init(FileName);
        }

        public SiteBase(List<String> fileData)
        {
            Init(fileData);
        }

        public void Init(String FileName)
        {

            List<String> fileData;

            fileData = LWGFunctions.ReadFileToStringList(FileName);

            Init(fileData);

        }

        public void Init(List<String> fileData)
        {

            List<String> values;

            for (var i = 0; i < fileData.Count; ++i)
            {
                values = fileData[i].Split(LWGFunctions.delimiters, StringSplitOptions.RemoveEmptyEntries).ToList();

                sites.Add(new Site(values[0], LWGFunctions.ConvertToDouble(values[1]), LWGFunctions.ConvertToDouble(values[2]), LWGFunctions.ConvertToDouble(values[3]), Convert.ToInt32(values[4])));
            }

            NumSites = sites.Count;

        }

        #endregion


        /// <summary>Return List of site names for drop-boxes</summary>
        public List<String> SiteNames(String path)
        {
            var names = new List<String>();

            foreach (var site in sites)
            {
                names.Add(site.Name);
            }
            return names;
        }

        /// <summary>Makes all sites visible for selection </summary>
        public void AllSites()
        {
            foreach (var site in sites) site.Status = true;
        }

        /// <summary> Distance between sites, in 100k m </summary>
        /// <returns>in 100 km</returns>
        public double SiteDistance(Site s1, Site s2)
        {
             double x;
             
            // Calculate from (Lat,Lon) the distance between two points in 100 km
            
            x= LWGFunctions.DistanceLatLon(s1.Lat,s1.Lon, s2.Lat,s2.Lon)/100.0;

            return(x);
            
            // differences in altitude will not affect the distance between sites,
            // because it is not clear what scale should be used
             //     z= s1.Alt - s2.Alt;
             //     return(sqrt( x*x+z*z) );
        }

        /// <summary> Get site with co-ordinates (x,y) </summary>
        /// <param name="x">lon, degree</param>
        /// <param name="y">lat, degree</param>
        /// <returns>site if found, null otherwise</returns>
        public Site GetSite(double x, double y) 
        {
             double eps=0.00001;

             foreach(var site in sites)
                 if( (Math.Abs(x-site.Lon) < eps) && (Math.Abs(y-site.Lat) < eps)) return(site);

             // No much has been found
             return(null);
        }
    
        /// <summary>Select OutSite from sites with minimum distance to InSite </summary>
        /// <param name="InSite"></param>
        /// <param name="OutSite"></param>
        /// <returns>Distance, km</returns>
        public double  Select(Site InSite, out Site OutSite)
        {
            double w, MinDist;
            int i;
            // Index is an index of used sites in Sites[]
            int Index;

            Site OutX = new Site();
            Index = -1;

            // This is the first candidate for a minimum distance from InSite
            for(i=0;i<NumSites;++i)
                     if( sites[i].Status )
                     {
                         OutX.Copy(sites[i]);
                         sites[i].Status = false;
                         Index = i;
                         break;   
                     }

            // If the Sites[] is empty throw the exeption
            if(Index < 0) throw new Exception("No sites are available for interpolation");

            MinDist = SiteDistance(InSite, OutX);

            // Select OutSite with minimum distance from InSite

            for(i=0;i<NumSites;++i)
            {
                if (!sites[i].Status) continue;

                w = SiteDistance(InSite,sites[i]);
                if ( w < MinDist ) 
                {
                    OutX.Copy(sites[i]);
                    sites[i].Status = false;

                    // Previously selected site should be return back to the pool of available sites
                    sites[Index].Status = true;
                    Index = i;
                    MinDist = w;
                }
            }

            OutSite = OutX;
            return(MinDist);
        }

//-----------------------------------------------------------------------
// Create irregular grid R km and save it as txt in FileName4Grid
        /// <summary>
        /// Create sub-grid R km and save it as txt in FileName4Grid
        /// </summary>
        /// <param name="FileName4Grid">File name to save results</param>
        /// <param name="R">distance between new sites, km</param>
        public void Grid(String FileName4Grid, double R)
        {

            SiteBase GridR = new SiteBase();
            int c;
            Site X;

            GridR.AddSite(sites[0]);
            sites[0].Status = false;

            c=1;

            while( c < NumSites-1)
            {
                try
                {
                    if(sites[c].Status && GridR.Select(sites[c],out X) >= R)
                    {
                        GridR.AddSite(sites[c]);
                        sites[c].Status = false;
                    };
                    ++c;
                }
                catch
                {
                    GridR.AddSite(sites[c]);
                    sites[c].Status = false;
                    ++c;
                }
                GridR.AllSites();
            };

            GridR.Save(FileName4Grid);

}

        public void AddSite(Site x)
        {
            sites.Add(x);
            NumSites = sites.Count;
        }

        public void Save(String FileName)
        {

            StringBuilder x = new StringBuilder();

            for (var i = 0; i < sites.Count; ++i) x.Append(sites[i].ToString());

            LWGFunctions.WriteToFile(x.ToString(), FileName);

        }
    }


}
