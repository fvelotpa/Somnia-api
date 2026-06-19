using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Mastri Contabilita&apos;
/// </summary>
[PrimaryKey("tb_codpcon", "tb_codmast")]
[Table("tabmast")]
public partial class tabmast
{
    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice Mastro
    /// </summary>
    [Key]
    public int tb_codmast { get; set; }

    /// <summary>
    /// Descrizione Mastro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmast { get; set; }

    /// <summary>
    /// Cod. classe di Contabilita&apos;
    /// </summary>
    public short tb_clasmast { get; set; }

    /// <summary>
    /// Rif. Bilancio Cee dare
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifceed { get; set; }

    /// <summary>
    /// Rif. Bilancio Cee avere
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifceea { get; set; }

    /// <summary>
    /// Rif. Bilancio Riclassificato dare
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifricd { get; set; }

    /// <summary>
    /// Rif. Bilancio Riclassificato avere
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifrica { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? tb_dummast { get; set; }

    /// <summary>
    /// Segno normale (dare/avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darave { get; set; } = null!;

    /// <summary>
    /// Tipo mastro (C/F/S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipomast { get; set; } = null!;

    /// <summary>
    /// Sezione di Bilancio (0, di solito, &lt;&gt;0 solo per i mastri con PDC del tipo MMMSSSSSS)
    /// </summary>
    public short tb_sezbilm { get; set; }

    /// <summary>
    /// Cod. controp. proposto alla creazione di un cliente\fornitore
    /// </summary>
    public int tb_agcontrop { get; set; }

    /// <summary>
    /// moltiplicatore mastro (1 + tanti zeri quanti sono i caratteri massimi del mastro)
    /// </summary>
    public int tb_moltipl { get; set; }

    [InverseProperty("tabmast")]
    public virtual ICollection<anagpc> anagpcs { get; set; } = new List<anagpc>();

    [InverseProperty("tabmast")]
    public virtual ICollection<mastric> mastrics { get; set; } = new List<mastric>();

    [ForeignKey("tb_codpcon, tb_clasmast")]
    [InverseProperty("tabmasts")]
    public virtual tabcla tabcla { get; set; } = null!;
}
