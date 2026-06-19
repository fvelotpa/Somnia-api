using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_riga")]
[Table("TTHLEA")]
public partial class TTHLEA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// riga (progr: 1=prima delle 8/settaggio ; 2 prima mezzora, ecc. fino all&apos;utlima mezzora settata poi 999 = oltre)
    /// </summary>
    [Key]
    public int tt_riga { get; set; }

    /// <summary>
    /// Descr. ora (es. 12,00 oppure 08,00 ) sessagesimale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ora { get; set; }

    /// <summary>
    /// testo giorno 1
    /// </summary>
    [Unicode(false)]
    public string? tt_testo01 { get; set; }

    /// <summary>
    /// colore 1 giorno (giallino se impegnato e colore tabtaco neutro)
    /// </summary>
    public int tt_ncol01 { get; set; }

    [Unicode(false)]
    public string? tt_testo02 { get; set; }

    public int tt_ncol02 { get; set; }

    [Unicode(false)]
    public string? tt_testo03 { get; set; }

    public int tt_ncol03 { get; set; }

    [Unicode(false)]
    public string? tt_testo04 { get; set; }

    public int tt_ncol04 { get; set; }

    [Unicode(false)]
    public string? tt_testo05 { get; set; }

    public int tt_ncol05 { get; set; }

    [Unicode(false)]
    public string? tt_testo06 { get; set; }

    public int tt_ncol06 { get; set; }

    [Unicode(false)]
    public string? tt_testo07 { get; set; }

    public int tt_ncol07 { get; set; }

    [Unicode(false)]
    public string? tt_testo08 { get; set; }

    public int tt_ncol08 { get; set; }

    [Unicode(false)]
    public string? tt_testo09 { get; set; }

    public int tt_ncol09 { get; set; }

    [Unicode(false)]
    public string? tt_testo10 { get; set; }

    public int tt_ncol10 { get; set; }

    [Unicode(false)]
    public string? tt_testo11 { get; set; }

    public int tt_ncol11 { get; set; }

    [Unicode(false)]
    public string? tt_testo12 { get; set; }

    public int tt_ncol12 { get; set; }

    [Unicode(false)]
    public string? tt_testo13 { get; set; }

    public int tt_ncol13 { get; set; }

    [Unicode(false)]
    public string? tt_testo14 { get; set; }

    public int tt_ncol14 { get; set; }

    [Unicode(false)]
    public string? tt_testo15 { get; set; }

    public int tt_ncol15 { get; set; }

    [Unicode(false)]
    public string? tt_testo16 { get; set; }

    public int tt_ncol16 { get; set; }

    [Unicode(false)]
    public string? tt_testo17 { get; set; }

    public int tt_ncol17 { get; set; }

    [Unicode(false)]
    public string? tt_testo18 { get; set; }

    public int tt_ncol18 { get; set; }

    [Unicode(false)]
    public string? tt_testo19 { get; set; }

    public int tt_ncol19 { get; set; }

    [Unicode(false)]
    public string? tt_testo20 { get; set; }

    public int tt_ncol20 { get; set; }

    [Unicode(false)]
    public string? tt_testo21 { get; set; }

    public int tt_ncol21 { get; set; }

    [Unicode(false)]
    public string? tt_testo22 { get; set; }

    public int tt_ncol22 { get; set; }

    [Unicode(false)]
    public string? tt_testo23 { get; set; }

    public int tt_ncol23 { get; set; }

    [Unicode(false)]
    public string? tt_testo24 { get; set; }

    public int tt_ncol24 { get; set; }

    [Unicode(false)]
    public string? tt_testo25 { get; set; }

    public int tt_ncol25 { get; set; }

    [Unicode(false)]
    public string? tt_testo26 { get; set; }

    public int tt_ncol26 { get; set; }

    [Unicode(false)]
    public string? tt_testo27 { get; set; }

    public int tt_ncol27 { get; set; }

    [Unicode(false)]
    public string? tt_testo28 { get; set; }

    public int tt_ncol28 { get; set; }

    [Unicode(false)]
    public string? tt_testo29 { get; set; }

    public int tt_ncol29 { get; set; }

    [Unicode(false)]
    public string? tt_testo30 { get; set; }

    public int tt_ncol30 { get; set; }
}
