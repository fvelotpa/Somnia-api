using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sezioni crediti d&apos;imposta imprese
/// </summary>
[PrimaryKey("tb_codcred", "tb_anno")]
[Table("tabcred")]
public partial class tabcred
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codcred { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descred { get; set; }

    /// <summary>
    /// Credito compensabile in dichiarazione (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_compens { get; set; } = null!;

    /// <summary>
    /// Codice tributo per recup.cred.su F24
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_tribrec { get; set; }

    /// <summary>
    /// Codice tributo per generazione cred.su F24
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_tribgen { get; set; }
}
