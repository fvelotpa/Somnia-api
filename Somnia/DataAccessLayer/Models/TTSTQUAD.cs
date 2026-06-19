using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_contocg", "tt_contoca", "codditt")]
[Table("TTSTQUAD")]
public partial class TTSTQUAD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// conto di cg
    /// </summary>
    [Key]
    public int tt_contocg { get; set; }

    /// <summary>
    /// conto di ca
    /// </summary>
    [Key]
    public int tt_contoca { get; set; }

    /// <summary>
    /// Saldo da Prinot
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldopn { get; set; }

    /// <summary>
    /// saldo da Priana (origine = pura C.A.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tt_saldopaa { get; set; }

    /// <summary>
    /// saldo da Priana (origine = C.G.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tt_saldopac { get; set; }

    /// <summary>
    /// saldo da Priana (origine = ore manodopera)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tt_saldopao { get; set; }

    /// <summary>
    /// saldo da Movmag
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tt_saldomg { get; set; }
}
