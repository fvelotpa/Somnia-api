using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie Clienti/Fornitori
/// </summary>
[PrimaryKey("tb_codpick", "codditt")]
[Table("tabpick")]
public partial class tabpick
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// CodiceID picking
    /// </summary>
    [Key]
    public int tb_codpick { get; set; }

    /// <summary>
    /// Descrizione picking
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_despick { get; set; }

    /// <summary>
    /// G=generato (solo picking) N= preso in carico P=sospeso S=completato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_chiuso { get; set; } = null!;

    /// <summary>
    /// Nome operatore relativo allo status
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnomest { get; set; } = null!;
}
