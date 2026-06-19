using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "tt_codcesp")]
[Table("TTREVTRE")]
public partial class TTREVTRE
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod.cespite ceduto
    /// </summary>
    [Key]
    public int tt_codcesp { get; set; }

    /// <summary>
    /// Importo costo di acquisto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_costoacq { get; set; }

    /// <summary>
    /// esercizio in cui è stato acquistato il cespite
    /// </summary>
    public short tt_esacq { get; set; }

    /// <summary>
    /// Prezzo cessione o valore normale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_przcess { get; set; }

    /// <summary>
    /// Percentuale di incidenza sugli investimenti fatti nell. agevolato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_percinc { get; set; }

    /// <summary>
    /// Valore del redditi detassato imputabile al cespite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valreddetas { get; set; }

    /// <summary>
    /// Importo della variaz. in aumento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_varaum { get; set; }
}
