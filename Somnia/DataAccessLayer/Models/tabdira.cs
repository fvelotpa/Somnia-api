using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella voci IRAP
/// </summary>
[Table("tabdira")]
public partial class tabdira
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_coddira { get; set; }

    /// <summary>
    /// Descrizione elemento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desdira { get; set; }

    /// <summary>
    /// R=ricavo; C=costo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tb_rico { get; set; }

    /// <summary>
    /// Sigla per Unico
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_sguni { get; set; } = null!;

    /// <summary>
    /// Sigla per 750
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_sg750 { get; set; } = null!;

    /// <summary>
    /// Sigla per 760
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_sg760 { get; set; } = null!;

    /// <summary>
    /// Sigla per 760 Bis
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_sg760b { get; set; } = null!;

    /// <summary>
    /// Indice vettore colonna 1 per redditi
    /// </summary>
    public short tb_idxcol1 { get; set; }

    /// <summary>
    /// Indice vettore colonna 2 per redditi
    /// </summary>
    public short tb_idxcol2 { get; set; }

    /// <summary>
    /// Indice vettore colonna 3 per redditi
    /// </summary>
    public short tb_idxcol3 { get; set; }
}
