using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "in_conto", "in_annpar", "in_alfpar", "in_numpar", "in_numrata", "in_numsottorata", "in_integr")]
[Table("apincassi")]
public partial class apincassi
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int in_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    [Key]
    public short in_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string in_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    [Key]
    public int in_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    [Key]
    public short in_numrata { get; set; }

    /// <summary>
    /// Numero sotto rata
    /// </summary>
    [Key]
    public short in_numsottorata { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string in_integr { get; set; } = null!;

    /// <summary>
    /// Importo (in negativo se in Avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal in_importo { get; set; }

    /// <summary>
    /// Importo in valuta (in negativo se in Avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal in_impval { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? in_note { get; set; }

    /// <summary>
    /// Cod. Pagamento
    /// </summary>
    public short in_codpaga { get; set; }

    /// <summary>
    /// Codice agente
    /// </summary>
    public short in_codcage { get; set; }

    /// <summary>
    /// Data pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? in_datpaga { get; set; }
}
