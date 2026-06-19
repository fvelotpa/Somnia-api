using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ind_idgruppo", "ind_idinput", "ind_idinputriga")]
[Table("inpnestd")]
public partial class inpnestd
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. Gruppo nesting
    /// </summary>
    [Key]
    public int ind_idgruppo { get; set; }

    /// <summary>
    /// N° Riga proposta
    /// </summary>
    [Key]
    public int ind_idinput { get; set; }

    /// <summary>
    /// N° Riga piazzamento
    /// </summary>
    [Key]
    public int ind_idinputriga { get; set; }

    /// <summary>
    /// N° Riga pezzo
    /// </summary>
    public int ind_riga { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ind_quant { get; set; }

    /// <summary>
    /// Lung. lato maggiore
    /// </summary>
    public int ind_lunglatosup { get; set; }

    /// <summary>
    /// Angolo taglio 1
    /// </summary>
    public int ind_angtagsx { get; set; }

    /// <summary>
    /// Angolo taglio 2
    /// </summary>
    public int ind_angtagdx { get; set; }
}
