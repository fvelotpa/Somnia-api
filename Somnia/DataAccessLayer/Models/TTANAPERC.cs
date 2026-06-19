using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "jp_conto", "codditt")]
[Table("TTANAPERC")]
public partial class TTANAPERC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. conto
    /// </summary>
    [Key]
    public int jp_conto { get; set; }

    /// <summary>
    /// Cognome o denominazione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? jp_cognden { get; set; }

    /// <summary>
    /// nome
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string? jp_nome { get; set; }

    /// <summary>
    /// sesso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string jp_sesso { get; set; } = null!;

    /// <summary>
    /// data nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? jp_datnasc { get; set; }

    /// <summary>
    /// Città di nascita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? jp_citnasc { get; set; }

    /// <summary>
    /// Provincia di nascita
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? jp_pronasc { get; set; }

    /// <summary>
    /// Stato di nascita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? jp_stanasc { get; set; }

    /// <summary>
    /// Indirizzo residenza
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? jp_indfisc { get; set; }

    /// <summary>
    /// Città residenza
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? jp_citfisc { get; set; }

    /// <summary>
    /// Provincia residenza
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? jp_profisc { get; set; }

    /// <summary>
    /// Stato residenza
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? jp_stafisc { get; set; }

    /// <summary>
    /// Tipo compenso abituale
    /// </summary>
    public short jp_codtpco { get; set; }

    /// <summary>
    /// cod. identificativo fiscale estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? jp_codfisest { get; set; }
}
