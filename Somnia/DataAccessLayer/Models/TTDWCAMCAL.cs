using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("cc_progr", "instid")]
[Table("TTDWCAMCAL")]
public partial class TTDWCAMCAL
{
    [Key]
    public int instid { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (dal counter del temporaneo, riscritto ogni volta)
    /// </summary>
    [Key]
    public int cc_progr { get; set; }

    /// <summary>
    /// nome tabella.campo 1. elem.
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? cc_fieldname1 { get; set; }

    /// <summary>
    /// nome tabella.campo 2. elem.
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? cc_fieldname2 { get; set; }

    /// <summary>
    /// tipo operazione algebrica +-x/
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_tipoop { get; set; } = null!;

    /// <summary>
    /// percentuale S/N T=trend V=trend valore M=media
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_perc { get; set; } = null!;

    /// <summary>
    /// calcolato sui subtotali S/N (N=su riga)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_suisubt { get; set; } = null!;

    /// <summary>
    /// alias del campo di tabdimd (1.o elem)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cc_alias1 { get; set; }

    /// <summary>
    /// alias del campo (2.o elem)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cc_alias2 { get; set; }

    /// <summary>
    /// alias del campo risultato (intest. colonna query/griglia)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cc_alias { get; set; }

    /// <summary>
    /// formula
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cc_formula { get; set; }
}
