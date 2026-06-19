using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aree download (SS)
/// </summary>
[PrimaryKey("adw_progr", "codditt")]
[Table("ssareedwl")]
public partial class ssareedwl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// chiave : num pregrissivo
    /// </summary>
    [Key]
    public int adw_progr { get; set; }

    /// <summary>
    /// livello nell&apos;albero (da &apos;0&apos;  per il livello &apos;tipo&apos;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string adw_livello { get; set; } = null!;

    /// <summary>
    /// descr tipo area  (tecnica ,reports ,aggionamenti ecc) (liv &apos;0&apos;)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string adw_tipo { get; set; } = null!;

    /// <summary>
    /// Prodotto : Business comp, Business sorg, Webness comp, Webness sorg..(Bus, Web, BusSrg, WebSrg
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string adw_codsspr { get; set; } = null!;

    /// <summary>
    /// desr. liv 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string adw_liv2 { get; set; } = null!;

    /// <summary>
    /// desr. liv 3
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string adw_liv3 { get; set; } = null!;

    /// <summary>
    /// desr. liv4
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string adw_liv4 { get; set; } = null!;

    /// <summary>
    /// desr. liv 5
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string adw_liv5 { get; set; } = null!;

    /// <summary>
    /// percorso relativo della cartella (puo&apos; non esserci) se non c&apos;è vedi al livello precedente
    /// </summary>
    [StringLength(255)]
    public string? adw_path { get; set; }
}
