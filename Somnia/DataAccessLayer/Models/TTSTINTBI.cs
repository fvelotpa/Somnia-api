using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tt_conto", "tt_codntra", "tt_codnomc", "tt_codrsta", "tt_codmpor", "tt_paeprov", "tt_paeorig", "tt_prodest", "tt_paedest", "tt_proorig", "tt_codfis", "tt_paeorigv")]
[Table("TTSTINTBIS")]
public partial class TTSTINTBI
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    [Key]
    public int tt_conto { get; set; }

    [Key]
    public short tt_codntra { get; set; }

    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string tt_codnomc { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_codrsta { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_codmpor { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_paeprov { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_paeorig { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_prodest { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_paedest { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tt_proorig { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tt_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_impval { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_valstat { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_massakg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_massaum2 { get; set; }

    /// <summary>
    /// non gestito per ora
    /// </summary>
    public int tt_rigaprog { get; set; }

    [Key]
    [StringLength(16)]
    [Unicode(false)]
    public string tt_codfis { get; set; } = null!;

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tt_paeorigv { get; set; } = null!;
}
