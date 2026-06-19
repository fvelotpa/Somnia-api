using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica corsi (SS)
/// </summary>
[PrimaryKey("codditt", "tb_codssco")]
[Table("tabssco")]
public partial class tabssco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Corso
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string tb_codssco { get; set; } = null!;

    /// <summary>
    /// descrCorso
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desssco { get; set; } = null!;

    /// <summary>
    /// tipologia del corso
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    /// <summary>
    /// area tematica del corso
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_area { get; set; } = null!;

    /// <summary>
    /// attivo (S o N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_attivo { get; set; } = null!;

    /// <summary>
    /// prezzo del corso
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_prezzo { get; set; }

    /// <summary>
    /// docente del corso
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_docente { get; set; }

    /// <summary>
    /// docente di backup
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_docente2 { get; set; }

    /// <summary>
    /// corso on-line (S o N, default N=in aula)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_online { get; set; } = null!;

    /// <summary>
    /// durata in ore del corso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_durata { get; set; }

    /// <summary>
    /// impegno di riservatezza richiesto (S o N, default N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_impris { get; set; } = null!;

    /// <summary>
    /// corso obbligatorio (S o N, default N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obblig { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Altre Note
    /// </summary>
    [Unicode(false)]
    public string? tb_note2 { get; set; }

    /// <summary>
    /// testo 1 per modulo adesione
    /// </summary>
    [Unicode(false)]
    public string? tb_noteades1 { get; set; }

    /// <summary>
    /// testo 2 per modulo adesione
    /// </summary>
    [Unicode(false)]
    public string? tb_noteades2 { get; set; }

    /// <summary>
    /// testo 3 per modulo adesione
    /// </summary>
    [Unicode(false)]
    public string? tb_noteades3 { get; set; }

    /// <summary>
    /// durata descrittiva del corso
    /// </summary>
    [StringLength(150)]
    [Unicode(false)]
    public string tb_duratadescr { get; set; } = null!;

    /// <summary>
    /// Codice Articolo usato sugli ordini (corrispondenza con il cod corso)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartord { get; set; } = null!;

    /// <summary>
    /// prezzo descrittivo del corso
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_prezzodescr { get; set; }
}
