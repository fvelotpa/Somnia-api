using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tkt_tipork", "tkt_conto", "tkt_serie")]
[Table("trktpbf")]
public partial class trktpbf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tkt_tipork { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/Fornitore
    /// </summary>
    [Key]
    public int tkt_conto { get; set; }

    /// <summary>
    /// Tipo Bolla Fattura
    /// </summary>
    public short tkt_tipobf { get; set; }

    /// <summary>
    /// Numero del Listino
    /// </summary>
    public short tkt_listino { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tkt_serie { get; set; } = null!;
}
