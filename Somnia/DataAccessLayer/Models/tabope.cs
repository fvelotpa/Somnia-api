using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici operazioni con l&apos;estero
/// </summary>
[PrimaryKey("tb_codopes", "tb_anno")]
public partial class tabope
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codopes { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desopes { get; set; }
}
