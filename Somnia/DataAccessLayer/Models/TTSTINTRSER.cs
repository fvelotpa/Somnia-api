using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTSTINTRSER")]
[Index("tt_progr", Name = "TTSTINTRSER_lc_progr", IsUnique = true)]
public partial class TTSTINTRSER
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    [Key]
    public int tt_progr { get; set; }

    public int tt_sezdogrif { get; set; }

    public short tt_annorif { get; set; }

    public int tt_protrif { get; set; }

    public short tt_sez3rif { get; set; }

    public int tt_conto { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? tt_codfis { get; set; }

    public short tt_codntra { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_impval { get; set; }

    public int tt_numfat { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tt_alffat { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? tt_datfat { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string tt_codnomc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tt_coderog { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tt_codmodi { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string tt_paepag { get; set; } = null!;
}
