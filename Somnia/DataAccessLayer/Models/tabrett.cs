using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipo Tessera
/// </summary>
[PrimaryKey("tb_codrett", "codditt")]
[Table("tabrett")]
public partial class tabrett
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Tipo Tessera
    /// </summary>
    [Key]
    public int tb_codrett { get; set; }

    /// <summary>
    /// Descrizione Tipo Tessera
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desrett { get; set; }

    /// <summary>
    /// Data Scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtscad { get; set; }

    /// <summary>
    /// Tipo tessera : C=CARD ; N= NO CARD
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    /// <summary>
    /// è una tessera di tipo prepagato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_prepagata { get; set; } = null!;

    /// <summary>
    /// Tessera per GPV, non valida per Contratti e Condizioni Commerciali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sologpv { get; set; } = null!;

    /// <summary>
    /// Codice Categoria
    /// </summary>
    public short tb_codcate { get; set; }
}
