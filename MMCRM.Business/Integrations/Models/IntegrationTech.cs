using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMCRM.Business.Integrations.Models
{
    public enum IntegrationTech // Seçilen programın “teknolojisi” (nasıl bağlanacağız?)
    {
        Sql = 1, // Zirve/Micro gibi doğrudan SQL bağlantısı.
        LogoObject = 2, // Logo Tiger/Go3 -> Logo Objects (COM/SDK).
        NetsisNetOpenX = 3, // Netsis -> NetOpenX (COM/SDK).
        LucaWeb = 4, // Luca -> Login/servis tabanlı (genelde web entegrasyon).
    }
}
