using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public static class DataProvider
    {
        public static List<string> GetAppointments() => new List<string>
        {
            "Patient A - 9:00 AM",
            "Patient B - 10:30 AM",
            "Patient C - 2:00 PM"
        };

        public static List<string> GetNotifications() => new List<string>
        {
            "Reminder: Patient B appointment at 10:30 AM"
        };

        public static List<string> GetInventory() => new List<string>
        {
            "Anesthetics (local anesthesia cartridges, topical gels)",
            "Rubber gloves (latex, nitrile, or vinyl)",
            "Face masks and face shields",
            "Sterilization pouches and disinfectants",
            "Dental cotton rolls and gauze pads",
            "Syringes and needles",
            "Dental burs and handpiece accessories",
            "Impression materials (alginate, silicone)",
            "X-ray films or digital sensor covers",
            "Patient bibs and suction tips"
        };

        public static List<string> GetAuditLogs() => new List<string>
        {
            "Doctor X added Patient A",
            "Assistant Y updated billing record"
        };
    }
}