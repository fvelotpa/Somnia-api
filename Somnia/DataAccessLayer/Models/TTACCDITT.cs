using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "opdi_opnome", "opdi_nomprog")]
[Table("TTACCDITT")]
public partial class TTACCDITT
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Nome utente
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string opdi_opnome { get; set; } = null!;

    /// <summary>
    /// Nome (sigla) ident. del programma
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string opdi_nomprog { get; set; } = null!;

    /// <summary>
    /// Abilitato S/N, sempre N per disabilitare!
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_abilit { get; set; } = null!;

    /// <summary>
    /// descrizione del programma (unbound)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? opdi_descr { get; set; }

    /// <summary>
    /// 1.o livello
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string opdi_liv1 { get; set; } = null!;

    /// <summary>
    /// 2.o livello
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string opdi_liv2 { get; set; } = null!;

    /// <summary>
    /// 3.o livello
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string opdi_liv3 { get; set; } = null!;

    /// <summary>
    /// Visibile S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_visible { get; set; } = null!;
}
