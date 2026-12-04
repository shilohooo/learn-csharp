/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System.Text;
using Org.Apache.Rocketmq;
using RocketMq.Client.Demo;

// Credential provider is optional for client configuration.
var clientConfig = new ClientConfig.Builder()
    .SetEndpoints("192.168.2.22:28081")
    // .SetCredentialsProvider(new StaticSessionCredentialsProvider("",""))
    .Build();

// Add your subscriptions.
const string consumerGroup = "cg_test";
const string topic = "topic_test";
var subscription = new Dictionary<string, FilterExpression>
    // Topic + Tag 过滤
    { { topic, new FilterExpression("*") } };

var pushConsumer = await new PushConsumer.Builder()
    .SetClientConfig(clientConfig)
    .SetConsumerGroup(consumerGroup)
    .SetSubscriptionExpression(subscription)
    .SetMessageListener(new CustomListener())
    .Build();

// var simpleConsumer = await new SimpleConsumer.Builder()
//     .SetAwaitDuration(TimeSpan.FromSeconds(30))
//     .SetClientConfig(clientConfig)
//     .SetConsumerGroup(consumerGroup)
//     .SetSubscriptionExpression(subscription)
//     .Build();
//
// List<MessageView> messageViews;
// do
// {
//     messageViews = await simpleConsumer.Receive(32, TimeSpan.FromSeconds(30));
//     foreach (var messageView in messageViews)
//     {
//         try
//         {
//             Console.WriteLine($"Simple Consume message={messageView}");
//             Console.WriteLine($"Message Body={Encoding.UTF8.GetString(messageView.Body)}");
//             await simpleConsumer.Ack(messageView);
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//         }
//     }
// } while (messageViews is { Count: > 0 });


Thread.Sleep(Timeout.Infinite);

// Close the push consumer if you don't need it anymore.
// await pushConsumer.DisposeAsync();

