using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi contab.analitica dc
/// </summary>
[Table("tabpeca")]
[Index("tb_codpeca", Name = "tabpeca_codditt", IsUnique = true)]
public partial class tabpeca
{
    /// <summary>
    /// codice pers. cont. analitica dc (sempre 1)
    /// </summary>
    [Key]
    public short tb_codpeca { get; set; }

    /// <summary>
    /// descr (non gestito)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_despeca { get; set; }

    /// <summary>
    /// Gestisci il  centro ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richcena { get; set; } = null!;

    /// <summary>
    /// Gestisci la  comemssa?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richcomm { get; set; } = null!;

    /// <summary>
    /// Gestisci la  linea ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richcfam { get; set; } = null!;

    /// <summary>
    /// Gestisci la  divisione ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richdivi { get; set; } = null!;

    /// <summary>
    /// Gestisci il  stabilim/fil/negozio ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richstab { get; set; } = null!;

    /// <summary>
    /// Gestisci il  articolo/fase ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richarti { get; set; } = null!;

    /// <summary>
    /// Gestisci il i cliente ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_richcli { get; set; } = null!;
}
