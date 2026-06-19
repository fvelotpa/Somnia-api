using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_conto", "tt_codntra", "tt_codnomc", "tt_meserif", "tt_trimrif", "tt_annorif", "tt_rigaprog", "tt_codfis")]
[Table("TTSTINTTER")]
public partial class TTSTINTTER
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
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
    public short tt_meserif { get; set; }

    [Key]
    public short tt_trimrif { get; set; }

    [Key]
    public short tt_annorif { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_impval { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_valstat { get; set; }

    [Key]
    public int tt_rigaprog { get; set; }

    [Key]
    [StringLength(16)]
    [Unicode(false)]
    public string tt_codfis { get; set; } = null!;
}
