using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie Clienti/Fornitori
/// </summary>
[PrimaryKey("tb_codcate", "codditt")]
[Table("tabcate")]
public partial class tabcate
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Categoria
    /// </summary>
    [Key]
    public short tb_codcate { get; set; }

    /// <summary>
    /// Descrizione Categoria
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descate { get; set; }

    /// <summary>
    /// Colore marker mappa BusinessUp
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_bupcolor { get; set; }
}
