using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ribaltamenti, valori da distribuire, per i centri di partenza
/// </summary>
[Table("cacoefcdc")]
[Index("coe_anno", Name = "cacoefcdc_cen_anno")]
[Index("coe_coddriv", Name = "cacoefcdc_cen_driver")]
[Index("coe_mese", Name = "cacoefcdc_cen_mese")]
[Index("coe_codcena", Name = "cacoefcdc_pd_codcenaori")]
public partial class cacoefcdc
{
    /// <summary>
    /// (DIM) (K)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (contatore )
    /// </summary>
    [Key]
    public int coe_progr { get; set; }

    /// <summary>
    /// Tipo Budget ecc.sempre E  (per le join)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_tipork { get; set; } = null!;

    /// <summary>
    /// Tipo di Centro di partenza (K)  P=princip/produttivo A=ausil./supporto C=comune/generali struttura indiretta   (  S= di servizio o struttura diretta(?) non gestito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_ttipcena { get; set; } = null!;

    /// <summary>
    /// Cod. Centro origine (K)
    /// </summary>
    public short coe_codcena { get; set; }

    /// <summary>
    /// cod gruppo aziende (K)
    /// </summary>
    public short coe_codgrua { get; set; }

    /// <summary>
    /// esercizio di gruppo (K)
    /// </summary>
    public short coe_escompg { get; set; }

    /// <summary>
    /// Esercizio (K)
    /// </summary>
    public short coe_escomp { get; set; }

    /// <summary>
    /// anno budget (K)
    /// </summary>
    public short coe_anno { get; set; }

    /// <summary>
    /// mese di budget (nell&apos;anno) (K)
    /// </summary>
    public short coe_mese { get; set; }

    /// <summary>
    /// n. revisione (0=base) (K)
    /// </summary>
    public short coe_rev { get; set; }

    /// <summary>
    /// cod. driver utilizzato per il ribaltamento (originei) (K)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string coe_coddriv { get; set; } = null!;

    /// <summary>
    /// tipo di rk : B=a budget, C=a consuntivo (K)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_budcons { get; set; } = null!;

    /// <summary>
    /// Importo totale costi da ribaltare per il driver
    /// </summary>
    [Column(TypeName = "money")]
    public decimal coe_importo { get; set; }

    /// <summary>
    /// qta totale costi da ribaltare per il driver
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal coe_qta { get; set; }

    /// <summary>
    /// Riga generata da ribaltamento (S/N) ad esempio da ribaltamento generato su centri comuni da riversare su centri principali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_darib { get; set; } = null!;

    /// <summary>
    /// Importi dove nella registrazione originaria è stato indicato sil il centro che la commessa (non dovranno essere ribaltati nuovamente su commesse)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_okcomm { get; set; } = null!;

    /// <summary>
    /// Importi dove nella registrazione originaria è stato indicato sil il centro che la linea (non dovranno essere ribaltati nuovamente su linee)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_okcfam { get; set; } = null!;

    /// <summary>
    /// Importi dove nella registrazione originaria è stato indicato sil il centro che la divisione (non dovranno essere ribaltati nuovamente su divisioni)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_okdivi { get; set; } = null!;

    /// <summary>
    /// Importi dove nella registrazione originaria è stato indicato sil il centro che lo stabilimento (non dovranno essere ribaltati nuovamente su stabilimenti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_okstab { get; set; } = null!;

    /// <summary>
    /// Importi dove nella registrazione originaria è stato indicato sil il centro che l&apos;articolo (non dovranno essere ribaltati nuovamente su articoli)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_okarti { get; set; } = null!;

    /// <summary>
    /// Importi dove nella registrazione originaria è stato indicato sil il centro che il cliente (non dovranno essere ribaltati nuovamente sui clienti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coe_okcli { get; set; } = null!;

    /// <summary>
    /// Cod. conto CA
    /// </summary>
    public int coe_conto { get; set; }

    /// <summary>
    /// anno della reg. che ha originato il movimento
    /// </summary>
    public short coe_annoreg { get; set; }

    /// <summary>
    /// mese della reg. che ha originato il movimento
    /// </summary>
    public short coe_mesereg { get; set; }
}
