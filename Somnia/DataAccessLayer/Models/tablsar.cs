using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco liste selezionate articoli
/// </summary>
[PrimaryKey("tb_codlsar", "codditt")]
[Table("tablsar")]
public partial class tablsar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. id. lista selezionata
    /// </summary>
    [Key]
    public short tb_codlsar { get; set; }

    /// <summary>
    /// descrizone della lista
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_deslsar { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_lsarnote { get; set; }

    /// <summary>
    /// data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtcomp { get; set; }

    /// <summary>
    /// Status inv-list (inventario su palamare) M=modificabile P=prelevato S=sospeso C=completato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_status { get; set; } = null!;

    /// <summary>
    /// Nome file pin (inv. su palmare)
    /// </summary>
    [StringLength(255)]
    public string? tb_nomfileinv { get; set; }

    /// <summary>
    /// Cod. magazzino (relativo al inv-list)
    /// </summary>
    public short tb_codmagap { get; set; }

    /// <summary>
    /// Nome operatore relativo allo status
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnomest { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int tb_conto { get; set; }

    /// <summary>
    /// Riferimento da riportare sul documento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_riferim { get; set; }

    /// <summary>
    /// Lista creata dalla funzione &quot;Lista libera&quot; della logistica su palmare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dalistalibera { get; set; } = null!;

    /// <summary>
    /// Nome PDF
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_nomepdf { get; set; }

    /// <summary>
    /// Query di sostituzioni/aggiornamento lista
    /// </summary>
    [Unicode(false)]
    public string? tb_query { get; set; }

    /// <summary>
    /// Data salvataggio query
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtaggquery { get; set; }
}
