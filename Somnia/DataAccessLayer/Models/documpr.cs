using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "doc_tippro", "doc_protoca", "doc_protanno", "doc_protocn")]
[Table("documpr")]
public partial class documpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo di protocollo E = posta in entrata U =  posta in uscita
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string doc_tippro { get; set; } = null!;

    /// <summary>
    /// Serie alfanumerica
    /// </summary>
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string doc_protoca { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short doc_protanno { get; set; }

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int doc_protocn { get; set; }

    /// <summary>
    /// Data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime doc_dataprot { get; set; }

    /// <summary>
    /// Oggetto del documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_oggetto { get; set; }

    /// <summary>
    /// Data di invio del documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? doc_dtdocinv { get; set; }

    /// <summary>
    /// Data di ricevimento del documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? doc_dtdocric { get; set; }

    /// <summary>
    /// Tipo mittente (I=interno, E=esterno, N=non codificato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? doc_tipomit { get; set; }

    /// <summary>
    /// Cod. di anagra per il mittente
    /// </summary>
    public int doc_conto { get; set; }

    /// <summary>
    /// Cod. di organig per il mittente
    /// </summary>
    public int doc_orprog { get; set; }

    /// <summary>
    /// Descrizione mittente non codificato
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_mitdiv { get; set; }

    /// <summary>
    /// Codice del compilatore del documento (da organig)
    /// </summary>
    public int doc_codcomp { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? doc_note { get; set; }

    /// <summary>
    /// Percorso file in archivio
    /// </summary>
    [StringLength(255)]
    public string? doc_path { get; set; }

    /// <summary>
    /// Data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? doc_datacomp { get; set; }

    /// <summary>
    /// Nome operatore che ha eseguito l&apos;inserimento
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string doc_opnome { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime doc_ultagg { get; set; }
}
