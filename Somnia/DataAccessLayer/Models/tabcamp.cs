using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Campagne commerciali (CRM)
/// </summary>
[PrimaryKey("tb_codcamp", "codditt")]
[Table("tabcamp")]
public partial class tabcamp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Campagna
    /// </summary>
    [Key]
    public short tb_codcamp { get; set; }

    /// <summary>
    /// Descrizione campagna
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descamp { get; set; }

    /// <summary>
    /// Status (A:attivo, N=annullato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_status { get; set; } = null!;

    /// <summary>
    /// Motivazione di stato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codmsta { get; set; } = null!;

    /// <summary>
    /// Nome operatore proprietario &apos; new crm : rel 15
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnomeinc { get; set; } = null!;

    /// <summary>
    /// Oggetto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_oggetto { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descr { get; set; }

    /// <summary>
    /// Tipo campagna
    /// </summary>
    public int tb_tipo { get; set; }

    /// <summary>
    /// Data inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datainiz { get; set; }

    /// <summary>
    /// Data fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datafine { get; set; }

    /// <summary>
    /// Percentuale di risposta attesa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_rispatt { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_opnome { get; set; }
}
