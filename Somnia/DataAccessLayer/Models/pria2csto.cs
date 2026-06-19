using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Mov di CADC per mese competenza - storico congelato
/// </summary>
[PrimaryKey("pac_progr", "pac_rigarg", "pac_codgrua", "pac_escompg", "pac_rev", "pac_datini", "codditt")]
[Table("pria2csto")]
[Index("pac_importo", Name = "pria2csto_keyqua")]
[Index("pac_rev", Name = "pria2csto_keysec")]
[Index("pac_escompg", Name = "pria2csto_keyter")]
[Index("pac_datini", Name = "pria2csto_pn_datini")]
public partial class pria2csto
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo (num registrazione, indipendente dalla data di registrazione)
    /// </summary>
    [Key]
    [Column(TypeName = "money")]
    public decimal pac_progr { get; set; }

    /// <summary>
    /// riga all interno del progressivo (reg. bilancianti)
    /// </summary>
    [Key]
    public int pac_rigarg { get; set; }

    /// <summary>
    /// cod gruppo aziende - REV
    /// </summary>
    [Key]
    public short pac_codgrua { get; set; }

    /// <summary>
    /// esercizio di gruppo - REV
    /// </summary>
    [Key]
    public short pac_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base) - REV
    /// </summary>
    [Key]
    public short pac_rev { get; set; }

    /// <summary>
    /// Dalla Data competenza econom.
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime pac_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pac_datfin { get; set; }

    /// <summary>
    /// Importo (in negativo i mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pac_importo { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pac_importoda { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pac_quant { get; set; }

    /// <summary>
    /// Quantità DA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pac_quantda { get; set; }
}
