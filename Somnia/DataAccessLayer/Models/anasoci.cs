using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("as_codsocio", "codditt")]
[Table("anasoci")]
[Index("as_nome", Name = "anasoci_Key2", IsUnique = true)]
public partial class anasoci
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice del socio
    /// </summary>
    [Key]
    public int as_codsocio { get; set; }

    /// <summary>
    /// Nome del socio
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string as_nome { get; set; } = null!;

    /// <summary>
    /// Città di nascita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_citnasc { get; set; }

    /// <summary>
    /// Provincia di nascita
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? as_pronasc { get; set; }

    /// <summary>
    /// Data di nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime as_datnasc { get; set; }

    /// <summary>
    /// Città di residenza
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_citres { get; set; }

    /// <summary>
    /// Provincia di residenza
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? as_prores { get; set; }

    /// <summary>
    /// Via o Piazza di residenza
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? as_indirres { get; set; }

    /// <summary>
    /// Codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? as_codfis { get; set; }

    /// <summary>
    /// Data di ingresso nella società
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime as_datingr { get; set; }

    /// <summary>
    /// Data di uscita dalla società
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_datuscita { get; set; }

    /// <summary>
    /// Quota totale da versare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_quota { get; set; }

    /// <summary>
    /// Quota mensile in lire/euro da versare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_quotamens { get; set; }

    /// <summary>
    /// Numero quote mensili da pagare
    /// </summary>
    public short as_numrate { get; set; }

    /// <summary>
    /// Numero delle rate già pagate
    /// </summary>
    public short as_ratepagate { get; set; }

    /// <summary>
    /// Quota totale versata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_quotavers { get; set; }

    /// <summary>
    /// data inizio pagamenti quote
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_dtinpagq { get; set; }
}
