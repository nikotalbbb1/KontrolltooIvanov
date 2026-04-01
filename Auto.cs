using System;
using System.Collections.Generic;
using System.Text;

namespace KontrolltooIvanov
{
    public class Auto
    {
        public string Mudel { get; set; }
        public double KutuseKulu { get; set; }
        public double PaagisOnKutust { get; set; }
        
        public static double ArvutaSoiduulatus(double paagisOnKutust, double kutuseKulu)
        {
            double tulemus = (paagisOnKutust / kutuseKulu * 100);
            return tulemus;
        }
    }
}
