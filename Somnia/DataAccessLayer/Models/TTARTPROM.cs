using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "apr_codart", "apr_codtpro")]
[Table("TTARTPROM")]
public partial class TTARTPROM
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string apr_codart { get; set; } = null!;

    /// <summary>
    /// Cod. promozione
    /// </summary>
    [Key]
    public short apr_codtpro { get; set; }

    /// <summary>
    /// descriz. dettaglio promozione (es. descr. del canvas di prodotti)
    /// </summary>
    public short apr_coddpro { get; set; }

    /// <summary>
    /// descrizione memo
    /// </summary>
    [Unicode(false)]
    public string? apr_note { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? apr_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? apr_opnome { get; set; }
}
