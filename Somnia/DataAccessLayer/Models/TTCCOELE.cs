using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ccs_tpop", "ccs_tpr", "ccs_prog", "ccs_prgt")]
[Table("TTCCOELES")]
public partial class TTCCOELE
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo Operazione (3 = ElecoSoci; 4 = Indic. Analit. Trasf.; 5 = Soci Entrati/Usciti)
    /// </summary>
    [Key]
    public short ccs_tpop { get; set; }

    /// <summary>
    /// TipoRecord (1 = Titolare; 2 = Cotitolare; 3 = Usofrutto; 4 = Nuda proprietà)
    /// </summary>
    [Key]
    public short ccs_tpr { get; set; }

    /// <summary>
    /// Progressivo per tipo
    /// </summary>
    [Key]
    public short ccs_prog { get; set; }

    /// <summary>
    /// Progressivo del Titolare associato
    /// </summary>
    [Key]
    public short ccs_prgt { get; set; }

    /// <summary>
    /// Denominazione
    /// </summary>
    [StringLength(65)]
    [Unicode(false)]
    public string? ccs_den { get; set; }

    /// <summary>
    /// Nome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ccs_nome { get; set; }

    /// <summary>
    /// Cognome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ccs_cogn { get; set; }

    /// <summary>
    /// Codice Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? ccs_cdfi { get; set; }

    /// <summary>
    /// Data di Nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ccs_dtna { get; set; }

    /// <summary>
    /// Sesso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ccs_sesso { get; set; }

    /// <summary>
    /// Ruolo (DA/AV)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ccs_ruolo { get; set; }

    /// <summary>
    /// Data Inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ccs_dtin { get; set; }

    /// <summary>
    /// Data Fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ccs_dtfn { get; set; }

    /// <summary>
    /// Data Trasferimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ccs_dttr { get; set; }

    /// <summary>
    /// Importo Azioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ccs_imaz { get; set; }

    /// <summary>
    /// Numero Azioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ccs_nmaz { get; set; }

    /// <summary>
    /// Tipo Azioni
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ccs_tpaz { get; set; }

    /// <summary>
    /// Descrizione Tipo Azioni
    /// </summary>
    [StringLength(65)]
    [Unicode(false)]
    public string? ccs_dsaz { get; set; }

    /// <summary>
    /// Tipo Proprietà
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ccs_tpti { get; set; }

    /// <summary>
    /// Descrizione Tipo Proprietà
    /// </summary>
    [StringLength(65)]
    [Unicode(false)]
    public string? ccs_dsti { get; set; }

    /// <summary>
    /// Tipo Persona Fisica/Giuridica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ccs_tpfg { get; set; }
}
