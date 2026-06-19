using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tt_progr", "instid", "codditt")]
[Table("TTFLDOSEL")]
public partial class TTFLDOSEL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progr automatico
    /// </summary>
    [Key]
    public int tt_progr { get; set; }

    /// <summary>
    /// tipo rk (doc e ordini)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    /// <summary>
    /// anno doc (doc e ordini)
    /// </summary>
    public short tt_anno { get; set; }

    /// <summary>
    /// serie doc (doc e ordini)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_serie { get; set; } = null!;

    /// <summary>
    /// num doc (doc e ordini)
    /// </summary>
    public int tt_numero { get; set; }

    /// <summary>
    /// cliente o fornitore
    /// </summary>
    public int tt_conto { get; set; }

    /// <summary>
    /// desc cliente /fornitore
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tt_desconto { get; set; }

    /// <summary>
    /// data reg (solo p.nota)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tt_datreg { get; set; }

    /// <summary>
    /// num reg. (solo p nota)
    /// </summary>
    public int tt_numreg { get; set; }

    /// <summary>
    /// n. riga (p.nota)
    /// </summary>
    public int tt_rigareg { get; set; }

    /// <summary>
    /// anno partita (solo p.nota e scadenziario)
    /// </summary>
    public short tt_annpar { get; set; }

    /// <summary>
    /// alfa partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_alfpar { get; set; } = null!;

    /// <summary>
    /// num partita (solo p.nota e scadnziario)
    /// </summary>
    public int tt_numpar { get; set; }

    /// <summary>
    /// n. rata (solo scadenze)
    /// </summary>
    public short tt_numrata { get; set; }
}
