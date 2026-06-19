using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni rating/sottotipopagamento
/// </summary>
[PrimaryKey("tb_codrtst", "codditt")]
[Table("tabrtst")]
public partial class tabrtst
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice id dellrecord , combinazione dei due sotto (es. &apos;00014&apos;
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codrtst { get; set; } = null!;

    /// <summary>
    /// Codice sottitipo Pagamento (es. 1)
    /// </summary>
    public short tb_codstpg { get; set; }

    /// <summary>
    /// id rating (fisso da 1 a 4) (es &apos;4&apos; )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trating { get; set; } = null!;

    /// <summary>
    /// tempo medio gg di ritardo incasso
    /// </summary>
    public short tb_ggritmed { get; set; }

    /// <summary>
    /// tempo medio gg di ritardo pagamento
    /// </summary>
    public short tb_ggritmedpag { get; set; }
}
