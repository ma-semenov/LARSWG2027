using System;
using System.IO;
using System.Text;

namespace LARSWG
{

/// <summary>
/// Class computes Climate Sensitivity Index for GCM, Period and Domain
/// </summary>
 public class CSIndex
    {

      public   bool MeanFlag, PrintHeaderFlag;
      public String GCMName;
      public String DomainName;
      public string periodName;
  

       // Sums of pr, tmax and tmin for cells used
       public double[]  pr = new double[12], 
                        tmax = new double[12], 
                        tmin = new double[12];

       // Total weight of cells used for calculating mean CSI
       double tw;

        public CSIndex()
        {
            PrintHeaderFlag = false;
        }

    /// <summary>
       /// Flash/Init CSI 
       /// </summary>
       /// <param name="domain">Domain name</param>
       /// <param name="GCM">GCM name</param>
       /// <param name="period">Pariod name</param>
       public void Init(String domain, String GCM, string period)
        {
            Flash(domain, GCM, period);
       }
       /// <summary>
       /// Flash/Init CSI 
       /// </summary>
       /// <param name="domain">Domain name</param>
       /// <param name="GCM">GCM name</param>
       /// <param name="period">Pariod name</param>
       public void Flash(String domain, String GCM, string period)
        {
           DomainName = domain;
           GCMName = GCM;
           periodName = period;
 
           tw = 0;
           MeanFlag = false;
           for (int i = 0; i < 12; ++i)
           {
               pr[i] = 0;
               tmax[i] = 0; 
               tmin[i] = 0;
           }
         }

       /// <summary>
       /// Add climate values for the cell
       /// </summary>
       /// <param name="sce">Scenario file</param>
       /// <param name="w">Wight</param>
        public void AddCell(Scenario sce, double w)
         {
           if(MeanFlag) throw(new Exception("Mean was computed"));

           for(int i=0; i<12; ++i)
           {
              pr[i]    += (w*sce.GCMmrain[i]);
              tmin[i]  += (w*sce.GCMmin[i]);
              tmax[i]  += (w*sce.GCMmax[i]);
           };
           // Keep track of tw - total weight
           tw +=w;

         }

        /// <summary>
        /// Calculate means over domain
        /// </summary>
        public void Mean()
        {
           
           // Can be calculated only once
           if(!MeanFlag)
           {
              for(int i=0; i<12; ++i)
              {
                 pr[i]   = pr[i]/tw;
                 tmin[i] = tmin[i]/tw;
                 tmax[i] = tmax[i]/tw;
              }
              MeanFlag = true;
           }
        }

        /// <summary>
        /// Save SCI as a text file
        /// </summary>
        /// <param name="SCIFile">Full path to SCI-file</param>
        public void  Save(String SCIFile)
        {

            int i;
            double x;
            StringBuilder fileData = new StringBuilder();
 
            if (!PrintHeaderFlag)
            {
               fileData.AppendLine(string.Format("DOMAIN\tGCM\tPERIOD\tRAINW\tRAINS\tRAINT\tTEMW\tTEMS\tTEMT") );
               PrintHeaderFlag = true;
            }

         
            fileData.Append(DomainName + "\t" + GCMName + "\t" +periodName +"\t");

            // output precipitation(winter, summer, and total) 
            
            //winter DJF
            x = (pr[0]+pr[1]+pr[11])/3.0;
            fileData.Append(String.Format("{0:0.000}", x) + "\t");
            
            //summer JJA
            x = (pr[5]+pr[6]+pr[7])/3.0;  
            fileData.Append(String.Format("{0:0.000}", x) + "\t");
            
            //annual total
            for(x=0, i=0;i<12;++i) x +=pr[i];
            x = x/12.0;
            
            fileData.Append(String.Format("{0:0.000}", x) + "\t"); 

            //// output temperature (winter, summer, and total)
            
            //winter
            x = (tmax[0] + tmax[1] + tmax[11] + tmin[0] + tmin[1] + tmin[11]) / 6.0;
            fileData.Append(String.Format("{0:0.000}", x) + "\t");
            
            //summer
            x = (tmax[5] + tmax[6] + tmax[7] + tmin[5] + tmin[6] + tmin[7]) / 6.0;
            fileData.Append(String.Format("{0:0.000}", x) + "\t");
            
            //total
            for (x = 0, i = 0; i < 12; ++i) x += (tmax[i] + tmin[i])/2.0; 
            x = x / 12.0;
            
            fileData.Append(String.Format("{0:0.000}", x) + "\t");

            // append to SCIFile as a line

            LWGFunctions.AppendLineToFile(fileData.ToString(), SCIFile);
  
        }
   }
}
