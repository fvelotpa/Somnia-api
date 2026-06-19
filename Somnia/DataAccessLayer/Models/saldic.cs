using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Saldi per modifica/ristampa bilancio
/// </summary>
[PrimaryKey("SA_SEZBIL", "SA_GRUPPO", "SA_CLASSE", "SA_MASTRO", "SA_SOTCON", "SA_SEGNOGRUPPO", "codditt", "sa_numbil")]
[Table("saldic")]
public partial class saldic
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// N. bilancio memorizzato
    /// </summary>
    [Key]
    public short sa_numbil { get; set; }

    /// <summary>
    /// Sez. di bilancio 1=stato patrim. 2=conto economico 3=conti d&apos;ordine 4 = conti riepilogativi
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_SEZBIL { get; set; }

    /// <summary>
    /// segno  del saldo del gruppo, o della classe o del mastro o del sottoconto (+=dare -=avere)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string SA_SEGNOGRUPPO { get; set; } = null!;

    /// <summary>
    /// codice gruppo
    /// </summary>
    [Key]
    public short SA_GRUPPO { get; set; }

    /// <summary>
    /// codice classe
    /// </summary>
    [Key]
    public short SA_CLASSE { get; set; }

    /// <summary>
    /// solo parte mastro (es. i byte 4 e 5 nello standard pdc)
    /// </summary>
    [Key]
    public int SA_MASTRO { get; set; }

    /// <summary>
    /// solo parte sottoconto (ultimi 4 byte, per esempio)
    /// </summary>
    [Key]
    public int SA_SOTCON { get; set; }

    /// <summary>
    /// Y=sez. di bilancio G=gruppo X=classe M=mastro C=cliente  F=fornitore  S= sottoconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? SA_TIPO { get; set; }

    /// <summary>
    /// composto da classe più mastro (per join con tabmast, se necessario) (nascosto)
    /// </summary>
    public int SA_CODMAST { get; set; }

    /// <summary>
    /// composto completo ( per join con anagra, se necessario) (nascosto)
    /// </summary>
    public int SA_CONTO { get; set; }

    /// <summary>
    /// descr del conto, del mastro, della classe, del gruppo , della sezione (a seconda del tipo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? SA_DESCR { get; set; }

    /// <summary>
    /// descr sezione (STATO PATRIM, ecc.) (solo per sa_gruppo=0 sa_classe=0 e sa_mastro=0) (nascosto)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESSEZ { get; set; }

    /// <summary>
    /// descr. gruppo (sempre, salvo che per gruppo=0) (nascosto)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESGRU { get; set; }

    /// <summary>
    /// descr. classe (sempre, salvo che per classe=0) (nascosto)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESCLAS { get; set; }

    /// <summary>
    /// descr mastri (sempre, salvo che per mastro=0) (nascosto)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESMAS { get; set; }

    /// <summary>
    /// saldo iniziale (negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_SALDIN { get; set; }

    /// <summary>
    /// totale dare o progressivo dare (escluso saldo iniziale dare)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTDARE { get; set; }

    /// <summary>
    /// totale avere o progressivo avere (escluso saldo iniziale avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTAVERE { get; set; }

    /// <summary>
    /// saldo periodo principale(negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_SALDO { get; set; }

    /// <summary>
    /// Colonna in stampa bilancio a sez. contrapp. (0=non interessa, 1=sez. opposta -; 2=dare; 3=avere) Serve per l&apos;opzione relativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sa_colbil { get; set; } = null!;

    /// <summary>
    /// cod. p.dei conti (nascosto)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string sa_codpcon { get; set; } = null!;

    /// <summary>
    /// codice gruppo (9999 se rk tot di sez.bil.) (nascosto) ma  usato in order by
    /// </summary>
    public short SA_GRUPPO9 { get; set; }

    /// <summary>
    /// codice classe (9999 se rk tot di gruppo) (nascosto)
    /// </summary>
    public short SA_CLASSE9 { get; set; }

    /// <summary>
    /// solo parte mastro (es. i byte 4 e 5 nello standard pdc) (999999999 se to. di classe) (nascosto)
    /// </summary>
    public int SA_MASTRO9 { get; set; }

    /// <summary>
    /// solo parte sottoconto (ultimi 4 byte, per esempio)  (999999999 se tot. di mastro) (nascosto)
    /// </summary>
    public int SA_SOTCON9 { get; set; }
}
