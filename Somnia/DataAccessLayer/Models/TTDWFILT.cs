using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("fi_progr", "instid")]
[Table("TTDWFILT")]
public partial class TTDWFILT
{
    [Key]
    public int instid { get; set; }

    [Key]
    public int fi_progr { get; set; }

    /// <summary>
    /// id. della dimensione o del fact (vedi tabdimd)
    /// </summary>
    public short fi_coddimd { get; set; }

    /// <summary>
    /// condizione not
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_not { get; set; } = null!;

    /// <summary>
    /// considera anche valori null
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_null { get; set; } = null!;

    /// <summary>
    /// tipo condiz: U=uguale Z=diverso A=maggiore B=minore C=magg o ug D = min o ug L=like T=tra
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? fi_tipocond { get; set; }

    /// <summary>
    /// valore (o primo valore)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fi_val1 { get; set; }

    /// <summary>
    /// valore (o primo valore)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fi_val2 { get; set; }

    /// <summary>
    /// descr. decodificata del 1.o valore
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fi_descrval1 { get; set; }

    /// <summary>
    /// alias del campo di tabdimd (potresse essere modifcato se anaext...)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fi_alias { get; set; }

    /// <summary>
    /// per i facts, filtro in where  (non usato per ora)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_filwhere { get; set; } = null!;

    /// <summary>
    /// alias del campo di tabdimd (quello originale)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fi_aliasorig { get; set; }
}
