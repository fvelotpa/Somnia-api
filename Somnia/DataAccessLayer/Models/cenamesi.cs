using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// dati entità elementare /mese
/// </summary>
[Table("cenamesi")]
[Index("cen_codcena", Name = "cenamesi_bu_codcena")]
[Index("cen_codcfam", Name = "cenamesi_bu_codcfam")]
[Index("cen_commeca", Name = "cenamesi_bu_commeca")]
[Index("cen_coddivi", Name = "cenamesi_bu_divi")]
[Index("cen_escomp", Name = "cenamesi_bu_escomp")]
[Index("cen_mese", Name = "cenamesi_bu_mese")]
[Index("cen_codstab", Name = "cenamesi_bu_stab")]
public partial class cenamesi
{
    /// <summary>
    /// (K)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (contatore )
    /// </summary>
    [Key]
    public int cen_progr { get; set; }

    /// <summary>
    /// Tipo Budget ecc. D=divisione, S=stab-fil E=centro C=commessa L=linea (K)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cen_tipork { get; set; } = null!;

    /// <summary>
    /// cod gruppo aziende (K)
    /// </summary>
    public short cen_codgrua { get; set; }

    /// <summary>
    /// esercizio di gruppo (K)
    /// </summary>
    public short cen_escompg { get; set; }

    /// <summary>
    /// Cod. Centro (K)
    /// </summary>
    public short cen_codcena { get; set; }

    /// <summary>
    /// Commessa (K)
    /// </summary>
    public int cen_commeca { get; set; }

    /// <summary>
    /// cod. divisione (DIM) (K)
    /// </summary>
    public short cen_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM) (K)
    /// </summary>
    public int cen_codstab { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto  (K)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cen_codcfam { get; set; } = null!;

    /// <summary>
    /// Esercizio (K)
    /// </summary>
    public short cen_escomp { get; set; }

    /// <summary>
    /// anno budget (K)
    /// </summary>
    public short cen_anno { get; set; }

    /// <summary>
    /// mese di budget (nell&apos;anno) (K)
    /// </summary>
    public short cen_mese { get; set; }

    /// <summary>
    /// n. revisione (0=base) (K)
    /// </summary>
    public short cen_rev { get; set; }

    /// <summary>
    /// cod driver utilizzato nel mese
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string? cen_coddriv { get; set; }

    /// <summary>
    /// Numero teste nel mese
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cen_nteste { get; set; }

    /// <summary>
    /// Numero mq nel mese
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cen_nmq { get; set; }

    /// <summary>
    /// Numero altro parametro driver nel mese
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cen_naltro { get; set; }
}
